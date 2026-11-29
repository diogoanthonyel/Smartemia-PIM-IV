using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Application.Dtos;
using Smartemia.Domain.Entidades;
using Smartemia.Domain.Enums;

namespace Smartemia.Application.Servicos;

public class AcessoService
{
    private const int HorasJanelaPresenca = 16;

    private readonly IApplicationDbContext _db;
    private readonly IDataHora _dataHora;
    private int _academiaId;

    public AcessoService(IApplicationDbContext db, IDataHora dataHora)
    {
        _db = db;
        _dataHora = dataHora;
    }

    public async Task<PassagemResponse> RegistrarPassagemAsync(
        int catracaId, int academiaId, PassagemRequest request, CancellationToken ct = default)
    {
        _academiaId = academiaId;
        var agora = _dataHora.Agora;

        var statusAcademia = await _db.Academias
            .Where(a => a.Id == academiaId)
            .Select(a => a.Status)
            .FirstAsync(ct);

        if (statusAcademia != Domain.Enums.StatusAcademia.Aprovada)
            return await RegistrarAsync(null, catracaId, request.Sentido,
                ResultadoAcesso.Negado,
                "Academia suspensa na plataforma Smartemia. Procure a recepção.", agora, ct);

        if (!Domain.Comum.CodigoCatraca.TentarInterpretar(
                request.QrConteudo, out var alunoIdLido, out var comAmigo, out var codigo))
            return await RegistrarAsync(null, catracaId, request.Sentido,
                ResultadoAcesso.Negado, "QR Code inválido", agora, ct);

        var aluno = await _db.Alunos
            .Include(a => a.Assinaturas).ThenInclude(s => s.Mensalidades)
            .Include(a => a.Assinaturas).ThenInclude(s => s.Plano)
            .FirstOrDefaultAsync(a => a.Id == alunoIdLido, ct);

        if (aluno is null || !aluno.Ativo)
            return await RegistrarAsync(null, catracaId, request.Sentido,
                ResultadoAcesso.Negado, "QR Code inválido ou aluno inativo", agora, ct);

        var janelaAtual = Domain.Comum.CodigoCatraca.Janela(_dataHora.AgoraUtc);
        if (!Domain.Comum.CodigoCatraca.Validar(
                aluno.QrToken, janelaAtual, comAmigo, codigo, out var janelaAceita))
            return await RegistrarAsync(aluno, catracaId, request.Sentido,
                ResultadoAcesso.Negado,
                "QR Code expirado ou inválido. Gere um novo no aplicativo.", agora, ct);

        var jaUsado = await _db.CodigosUsados.AnyAsync(c =>
            c.AlunoId == aluno.Id && c.Janela == janelaAceita && c.ComAmigo == comAmigo, ct);

        if (jaUsado)
            return await RegistrarAsync(aluno, catracaId, request.Sentido,
                ResultadoAcesso.Negado,
                "QR Code já utilizado. Aguarde o próximo código no aplicativo.", agora, ct);

        _db.CodigosUsados.Add(new CodigoUsado
        {
            AlunoId = aluno.Id,
            Janela = janelaAceita,
            ComAmigo = comAmigo,
            UsadoEm = agora,
        });

        await _db.CodigosUsados
            .Where(c => c.UsadoEm < agora.AddMinutes(-15))
            .ExecuteDeleteAsync(ct);

        if (aluno.AcademiaId != academiaId)
            return await RegistrarAsync(null, catracaId, request.Sentido,
                ResultadoAcesso.Negado, "QR Code não pertence a esta academia.", agora, ct);

        if (request.Sentido == SentidoAcesso.Saida)
            return await RegistrarAsync(aluno, catracaId, request.Sentido,
                ResultadoAcesso.Liberado, "Saída registrada. Até a próxima!", agora, ct);

        if (await EstaDentroAsync(aluno.Id, agora, ct))
            return await RegistrarAsync(aluno, catracaId, request.Sentido,
                ResultadoAcesso.Negado, "Aluno já consta como presente na academia (antipassback).", agora, ct);

        var assinatura = aluno.AssinaturaVigente();

        if (assinatura is null)
            return await RegistrarAsync(aluno, catracaId, request.Sentido,
                ResultadoAcesso.Negado, "Nenhum plano contratado. Assine um plano pelo app.", agora, ct);

        if (assinatura.Status == StatusAssinatura.AguardandoPagamento)
            return await RegistrarAsync(aluno, catracaId, request.Sentido,
                ResultadoAcesso.Negado,
                "Plano aguardando o pagamento da primeira mensalidade. Pague pelo app para liberar.", agora, ct);

        if (assinatura.Status == StatusAssinatura.Bloqueada)
            return await RegistrarAsync(aluno, catracaId, request.Sentido,
                ResultadoAcesso.Negado, "Acesso bloqueado: mensalidade em atraso. Regularize pelo app.", agora, ct);

        if (assinatura.EstaInadimplente(agora))
        {
            assinatura.Bloquear("Mensalidade vencida além da tolerância (bloqueio na catraca)", agora);
            return await RegistrarAsync(aluno, catracaId, request.Sentido,
                ResultadoAcesso.Negado, "Acesso bloqueado: mensalidade em atraso. Regularize pelo app.", agora, ct);
        }

        if (assinatura.Plano.AcessosPorSemana is not null)
        {
            var hoje = DateOnly.FromDateTime(agora);
            var diasTreinados = await DiasTreinadosNaSemanaAsync(aluno.Id, agora, ct);

            if (!assinatura.Plano.PermiteNovaEntrada(diasTreinados.Count, diasTreinados.Contains(hoje)))
                return await RegistrarAsync(aluno, catracaId, request.Sentido,
                    ResultadoAcesso.Negado,
                    $"Limite semanal do plano atingido ({assinatura.Plano.AcessosPorSemana}x por semana). " +
                    "Faça upgrade pelo app para treinar mais vezes.", agora, ct);
        }

        var primeiroNome = aluno.Nome.Split(' ')[0];
        var giros = 1;
        var mensagem = $"Bem-vindo(a), {primeiroNome}! Bom treino.";

        if (comAmigo)
        {
            if (assinatura.Plano.PermiteAmigoTreino)
            {
                giros = 2;
                mensagem = $"Bem-vindo(a), {primeiroNome}! Você e seu convidado estão liberados.";

                _db.RegistrosAcesso.Add(new RegistroAcesso
                {
                    AcademiaId = academiaId,
                    AlunoId = null,
                    CatracaId = catracaId,
                    DataHora = agora,
                    Sentido = SentidoAcesso.Entrada,
                    Resultado = ResultadoAcesso.Liberado,
                    Motivo = $"Convidado (Amigo do Treino) de {aluno.Nome}"
                });
            }
            else
            {
                mensagem = $"Bem-vindo(a), {primeiroNome}! Seu plano não inclui o " +
                           "Amigo do Treino — apenas a sua entrada foi liberada.";
            }
        }

        return await RegistrarAsync(aluno, catracaId, request.Sentido,
            ResultadoAcesso.Liberado, mensagem, agora, ct, giros);
    }

    private async Task<HashSet<DateOnly>> DiasTreinadosNaSemanaAsync(
        int alunoId, DateTime agora, CancellationToken ct)
    {
        var hoje = DateOnly.FromDateTime(agora);
        var diasDesdeSegunda = ((int)hoje.DayOfWeek + 6) % 7;
        var inicioSemana = hoje.AddDays(-diasDesdeSegunda).ToDateTime(TimeOnly.MinValue);

        var datas = await _db.RegistrosAcesso
            .Where(r => r.AlunoId == alunoId
                        && r.Resultado == ResultadoAcesso.Liberado
                        && r.Sentido == SentidoAcesso.Entrada
                        && r.DataHora >= inicioSemana)
            .Select(r => r.DataHora)
            .ToListAsync(ct);

        return datas.Select(DateOnly.FromDateTime).ToHashSet();
    }

    public async Task<bool> EstaDentroAsync(int alunoId, DateTime agora, CancellationToken ct = default)
    {
        var inicioJanela = agora.AddHours(-HorasJanelaPresenca);

        var ultimo = await _db.RegistrosAcesso
            .Where(r => r.AlunoId == alunoId
                        && r.Resultado == ResultadoAcesso.Liberado
                        && r.DataHora >= inicioJanela)
            .OrderByDescending(r => r.DataHora)
            .Select(r => (SentidoAcesso?)r.Sentido)
            .FirstOrDefaultAsync(ct);

        return ultimo == SentidoAcesso.Entrada;
    }

    private async Task<PassagemResponse> RegistrarAsync(
        Aluno? aluno, int catracaId, SentidoAcesso sentido,
        ResultadoAcesso resultado, string mensagem, DateTime agora,
        CancellationToken ct, int giros = 1)
    {
        _db.RegistrosAcesso.Add(new RegistroAcesso
        {
            AcademiaId = _academiaId,
            AlunoId = aluno?.Id,
            CatracaId = catracaId,
            DataHora = agora,
            Sentido = sentido,
            Resultado = resultado,
            Motivo = resultado == ResultadoAcesso.Negado ? mensagem : null
        });

        await _db.SaveChangesAsync(ct);

        return new PassagemResponse(
            resultado == ResultadoAcesso.Liberado, mensagem, aluno?.Nome,
            resultado == ResultadoAcesso.Liberado ? giros : 0);
    }
}
