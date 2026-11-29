using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Application.Dtos;
using Smartemia.Domain.Enums;

namespace Smartemia.Application.Servicos;

public class DashboardService
{
    private const int HorasJanelaPresenca = 16;

    private readonly IApplicationDbContext _db;
    private readonly IDataHora _dataHora;

    public DashboardService(IApplicationDbContext db, IDataHora dataHora)
    {
        _db = db;
        _dataHora = dataHora;
    }

    public async Task<List<PresenteDto>> PresentesAgoraAsync(int academiaId, CancellationToken ct = default)
    {
        var inicioJanela = _dataHora.Agora.AddHours(-HorasJanelaPresenca);

        var registros = await _db.RegistrosAcesso
            .Where(r => r.AcademiaId == academiaId
                        && r.AlunoId != null
                        && r.Resultado == ResultadoAcesso.Liberado
                        && r.DataHora >= inicioJanela)
            .Include(r => r.Aluno)
            .OrderBy(r => r.DataHora)
            .ToListAsync(ct);

        return registros
            .GroupBy(r => r.AlunoId!.Value)
            .Select(g => g.Last())
            .Where(r => r.Sentido == SentidoAcesso.Entrada)
            .Select(r => new PresenteDto(r.AlunoId!.Value, r.Aluno!.Nome, r.DataHora))
            .OrderBy(p => p.EntradaEm)
            .ToList();
    }

    public async Task<FluxoDiaDto> FluxoDoDiaAsync(
        int academiaId, DateOnly? data = null, CancellationToken ct = default)
    {
        var dia = data ?? _dataHora.Hoje;
        var inicio = dia.ToDateTime(TimeOnly.MinValue);
        var fim = inicio.AddDays(1);

        var registros = await _db.RegistrosAcesso
            .Where(r => r.AcademiaId == academiaId && r.DataHora >= inicio && r.DataHora < fim)
            .ToListAsync(ct);

        var porHora = registros
            .Where(r => r.Resultado == ResultadoAcesso.Liberado)
            .GroupBy(r => r.DataHora.Hour)
            .OrderBy(g => g.Key)
            .Select(g => new FluxoHoraDto(
                g.Key,
                g.Count(r => r.Sentido == SentidoAcesso.Entrada),
                g.Count(r => r.Sentido == SentidoAcesso.Saida)))
            .ToList();

        var presentes = dia == _dataHora.Hoje ? (await PresentesAgoraAsync(academiaId, ct)).Count : 0;

        return new FluxoDiaDto(
            dia,
            registros.Count(r => r.Resultado == ResultadoAcesso.Liberado && r.Sentido == SentidoAcesso.Entrada),
            registros.Count(r => r.Resultado == ResultadoAcesso.Liberado && r.Sentido == SentidoAcesso.Saida),
            registros.Count(r => r.Resultado == ResultadoAcesso.Negado),
            presentes,
            porHora);
    }

    public async Task<EstatisticasAcademiaDto> EstatisticasAsync(
        int academiaId, int dias = 30, CancellationToken ct = default)
    {
        dias = Math.Clamp(dias, 7, 180);
        var corte = _dataHora.Agora.AddDays(-dias);

        var alunosAtivos = await _db.Alunos
            .CountAsync(a => a.AcademiaId == academiaId && a.Ativo, ct);
        var alunosInativos = await _db.Alunos
            .CountAsync(a => a.AcademiaId == academiaId && !a.Ativo, ct);

        var assinaturas = await _db.Assinaturas
            .Where(s => s.Aluno.AcademiaId == academiaId)
            .GroupBy(s => s.Status)
            .Select(g => new { Status = g.Key, Total = g.Count() })
            .ToListAsync(ct);

        var entradas = await _db.RegistrosAcesso
            .Where(r => r.AcademiaId == academiaId
                        && r.AlunoId != null
                        && r.Resultado == ResultadoAcesso.Liberado
                        && r.Sentido == SentidoAcesso.Entrada
                        && r.DataHora >= corte)
            .Select(r => new { AlunoId = r.AlunoId!.Value, Nome = r.Aluno!.Nome, r.DataHora })
            .ToListAsync(ct);

        var porHora = entradas
            .GroupBy(e => e.DataHora.Hour)
            .Select(g => new EntradasHoraDto(g.Key, g.Count()))
            .OrderBy(h => h.Hora)
            .ToList();

        string[] nomesDias = ["Domingo", "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado"];
        var porDiaSemana = entradas
            .GroupBy(e => (int)e.DataHora.DayOfWeek)
            .Select(g => new EntradasDiaSemanaDto(g.Key, nomesDias[g.Key], g.Count()))
            .OrderBy(d => d.DiaSemana == 0 ? 7 : d.DiaSemana)
            .ToList();

        var frequentes = entradas
            .GroupBy(e => new { e.AlunoId, e.Nome })
            .Select(g => new AlunoFrequenteDto(
                g.Key.AlunoId, g.Key.Nome,
                g.Select(x => DateOnly.FromDateTime(x.DataHora)).Distinct().Count(),
                g.Count(),
                g.Max(x => x.DataHora)))
            .OrderByDescending(f => f.DiasTreinados)
            .ThenByDescending(f => f.Entradas)
            .Take(10)
            .ToList();

        return new EstatisticasAcademiaDto(
            dias,
            alunosAtivos,
            alunosInativos,
            assinaturas.FirstOrDefault(s => s.Status == StatusAssinatura.Ativa)?.Total ?? 0,
            assinaturas.FirstOrDefault(s => s.Status == StatusAssinatura.Bloqueada)?.Total ?? 0,
            assinaturas.FirstOrDefault(s => s.Status == StatusAssinatura.AguardandoPagamento)?.Total ?? 0,
            porHora.OrderByDescending(h => h.Entradas).Select(h => (int?)h.Hora).FirstOrDefault(),
            porHora.Count > 1
                ? porHora.OrderBy(h => h.Entradas).Select(h => (int?)h.Hora).FirstOrDefault()
                : null,
            porHora,
            porDiaSemana,
            frequentes);
    }

    public async Task<FaturamentoDto> FaturamentoAsync(
        int academiaId, int meses = 12, CancellationToken ct = default)
    {
        meses = Math.Clamp(meses, 1, 24);
        var hoje = _dataHora.Hoje;
        var inicio = new DateOnly(hoje.Year, hoje.Month, 1).AddMonths(-(meses - 1));

        var mensalidades = await _db.Mensalidades
            .Where(m => m.Assinatura.Aluno.AcademiaId == academiaId && m.Competencia >= inicio)
            .Select(m => new { m.Competencia, m.Valor, m.Status })
            .ToListAsync(ct);

        var porMes = Enumerable.Range(0, meses)
            .Select(i => inicio.AddMonths(i))
            .Select(competencia =>
            {
                var doMes = mensalidades.Where(m => m.Competencia == competencia).ToList();
                return new FaturamentoMesDto(
                    competencia,
                    doMes.Where(m => m.Status == StatusMensalidade.Paga).Sum(m => m.Valor),
                    doMes.Where(m => m.Status is StatusMensalidade.Aberta or StatusMensalidade.Vencida)
                        .Sum(m => m.Valor),
                    doMes.Count(m => m.Status == StatusMensalidade.Paga),
                    doMes.Count(m => m.Status is StatusMensalidade.Aberta or StatusMensalidade.Vencida));
            })
            .ToList();

        var atual = porMes[^1];
        var anterior = porMes.Count >= 2 ? porMes[^2] : null;

        return new FaturamentoDto(
            atual.Recebido, atual.EmAberto, anterior?.Recebido ?? 0m, atual.Pagas, porMes);
    }

    public async Task<List<RegistroAcessoDto>> HistoricoAsync(
        int academiaId, DateOnly? de = null, DateOnly? ate = null, string? nomeAluno = null,
        bool apenasNegados = false, int limite = 200, CancellationToken ct = default)
    {
        var query = _db.RegistrosAcesso
            .Where(r => r.AcademiaId == academiaId)
            .Include(r => r.Aluno)
            .Include(r => r.Catraca)
            .AsQueryable();

        if (de is not null)
            query = query.Where(r => r.DataHora >= de.Value.ToDateTime(TimeOnly.MinValue));
        if (ate is not null)
            query = query.Where(r => r.DataHora < ate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue));
        if (!string.IsNullOrWhiteSpace(nomeAluno))
            query = query.Where(r => r.Aluno != null && r.Aluno.Nome.Contains(nomeAluno));
        if (apenasNegados)
            query = query.Where(r => r.Resultado == ResultadoAcesso.Negado);

        return await query
            .OrderByDescending(r => r.DataHora)
            .Take(Math.Clamp(limite, 1, 50_000))
            .Select(r => new RegistroAcessoDto(
                r.Id, r.DataHora,
                r.Aluno != null ? r.Aluno.Nome : null,
                r.Catraca.Codigo,
                r.Sentido.ToString(),
                r.Resultado.ToString(),
                r.Motivo))
            .ToListAsync(ct);
    }
}
