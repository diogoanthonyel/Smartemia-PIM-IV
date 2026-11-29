using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Application.Dtos;
using Smartemia.Domain.Entidades;
using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Application.Servicos;

public class AssinaturaService
{
    private readonly IApplicationDbContext _db;
    private readonly IDataHora _dataHora;

    public AssinaturaService(IApplicationDbContext db, IDataHora dataHora)
    {
        _db = db;
        _dataHora = dataHora;
    }

    public async Task<List<PlanoDto>> ListarPlanosAsync(int academiaId, CancellationToken ct = default) =>
        await _db.Planos
            .Where(p => p.Ativo && p.AcademiaId == academiaId)
            .OrderBy(p => p.PrecoMensal)
            .Select(p => new PlanoDto(
                p.Id, p.Nome, p.Descricao, p.PrecoMensal, p.FidelidadeMeses,
                p.AcessosPorSemana, p.PermiteAmigoTreino))
            .ToListAsync(ct);

    public async Task<PlanoDto> CriarPlanoAsync(
        int academiaId, CriarPlanoRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new RegraDeNegocioException("Informe o nome do plano.");
        if (request.PrecoMensal <= 0)
            throw new RegraDeNegocioException("O preço mensal deve ser maior que zero.");
        if (request.AcessosPorSemana is < 1 or > 7)
            throw new RegraDeNegocioException("Acessos por semana deve estar entre 1 e 7 (ou vazio para livre).");

        var plano = new Plano
        {
            AcademiaId = academiaId,
            Nome = request.Nome.Trim(),
            Descricao = request.Descricao,
            PrecoMensal = request.PrecoMensal,
            AcessosPorSemana = request.AcessosPorSemana,
            PermiteAmigoTreino = request.PermiteAmigoTreino,
            FidelidadeMeses = 1
        };

        _db.Planos.Add(plano);
        await _db.SaveChangesAsync(ct);

        return new PlanoDto(
            plano.Id, plano.Nome, plano.Descricao, plano.PrecoMensal,
            plano.FidelidadeMeses, plano.AcessosPorSemana, plano.PermiteAmigoTreino);
    }

    public async Task DesativarPlanoAsync(int academiaId, int planoId, CancellationToken ct = default)
    {
        var plano = await _db.Planos.FirstOrDefaultAsync(
            p => p.Id == planoId && p.AcademiaId == academiaId, ct)
            ?? throw new RegraDeNegocioException("Plano não encontrado nesta academia.");

        plano.Ativo = false;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<AssinaturaDto> AssinarAsync(int alunoId, int planoId, CancellationToken ct = default)
    {
        var agora = _dataHora.Agora;
        var hoje = _dataHora.Hoje;

        var aluno = await _db.Alunos.FirstOrDefaultAsync(a => a.Id == alunoId, ct)
            ?? throw new RegraDeNegocioException("Aluno não encontrado.");

        var plano = await _db.Planos.FirstOrDefaultAsync(
            p => p.Id == planoId && p.Ativo && p.AcademiaId == aluno.AcademiaId, ct)
            ?? throw new RegraDeNegocioException("Plano não encontrado ou inativo nesta academia.");

        var jaTemVigente = await _db.Assinaturas.AnyAsync(
            s => s.AlunoId == alunoId && s.Status != StatusAssinatura.Cancelada, ct);

        if (jaTemVigente)
            throw new RegraDeNegocioException("Você já possui uma assinatura vigente. Cancele-a antes de trocar de plano.");

        var assinatura = new Assinatura
        {
            AlunoId = alunoId,
            PlanoId = plano.Id,
            InicioEm = agora,
            Mensalidades =
            {
                new Mensalidade
                {
                    Competencia = new DateOnly(hoje.Year, hoje.Month, 1),
                    Vencimento = hoje,
                    Valor = plano.PrecoMensal
                }
            }
        };

        assinatura.AguardarPagamento();

        _db.Assinaturas.Add(assinatura);
        await _db.SaveChangesAsync(ct);

        return new AssinaturaDto(
            assinatura.Id, plano.Nome, plano.PrecoMensal,
            assinatura.InicioEm, assinatura.Status.ToString(), assinatura.MotivoBloqueio);
    }

    public async Task CancelarMinhaAsync(int alunoId, CancellationToken ct = default)
    {
        var assinatura = await _db.Assinaturas
            .Include(s => s.Mensalidades)
            .Where(s => s.AlunoId == alunoId && s.Status != StatusAssinatura.Cancelada)
            .OrderByDescending(s => s.InicioEm)
            .FirstOrDefaultAsync(ct)
            ?? throw new RegraDeNegocioException("Você não possui uma assinatura vigente para cancelar.");

        assinatura.Cancelar(_dataHora.Agora);
        await _db.SaveChangesAsync(ct);
    }

    public async Task CancelarAsync(int assinaturaId, int? academiaId = null, CancellationToken ct = default)
    {
        var assinatura = await _db.Assinaturas
            .Include(s => s.Mensalidades)
            .Include(s => s.Aluno)
            .FirstOrDefaultAsync(s => s.Id == assinaturaId, ct)
            ?? throw new RegraDeNegocioException("Assinatura não encontrada.");

        if (academiaId is not null && assinatura.Aluno.AcademiaId != academiaId)
            throw new RegraDeNegocioException("Esta assinatura não pertence a um aluno desta academia.");

        assinatura.Cancelar(_dataHora.Agora);
        await _db.SaveChangesAsync(ct);
    }
}
