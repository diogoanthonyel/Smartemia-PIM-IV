using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Application.Dtos;
using Smartemia.Domain.Entidades;
using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Application.Servicos;

public class FaturaService
{
    private readonly IApplicationDbContext _db;
    private readonly IDataHora _dataHora;

    public FaturaService(IApplicationDbContext db, IDataHora dataHora)
    {
        _db = db;
        _dataHora = dataHora;
    }

    public async Task<List<FaturaDto>> ListarAsync(int academiaId, CancellationToken ct = default) =>
        await _db.Faturas
            .Where(f => f.AcademiaId == academiaId)
            .OrderByDescending(f => f.Competencia)
            .Select(f => new FaturaDto(
                f.Id, f.Competencia, f.Vencimento, f.Valor, f.Status.ToString(), f.PagaEm))
            .ToListAsync(ct);

    public async Task<FaturaDto> PagarAsync(
        int faturaId, int? academiaId, string formaPagamento, CancellationToken ct = default)
    {
        var fatura = await _db.Faturas
            .Include(f => f.Academia).ThenInclude(a => a.Faturas)
            .FirstOrDefaultAsync(f => f.Id == faturaId, ct)
            ?? throw new RegraDeNegocioException("Fatura não encontrada.");

        if (academiaId is not null && fatura.AcademiaId != academiaId)
            throw new RegraDeNegocioException("Esta fatura não pertence à sua academia.");

        fatura.RegistrarPagamento(_dataHora.Agora, formaPagamento);

        var aindaDeve = fatura.Academia.Faturas.Any(f =>
            f.Status is StatusMensalidade.Aberta or StatusMensalidade.Vencida);

        if (!aindaDeve && fatura.Academia.Status == StatusAcademia.Suspensa)
            fatura.Academia.Reativar();

        await _db.SaveChangesAsync(ct);

        return new FaturaDto(
            fatura.Id, fatura.Competencia, fatura.Vencimento, fatura.Valor,
            fatura.Status.ToString(), fatura.PagaEm);
    }

    public async Task<FinanceiroPlataformaDto> VisaoPlataformaAsync(
        int meses = 12, CancellationToken ct = default)
    {
        meses = Math.Clamp(meses, 1, 24);
        var hoje = _dataHora.Hoje;
        var inicio = new DateOnly(hoje.Year, hoje.Month, 1).AddMonths(-(meses - 1));

        var faturas = await _db.Faturas
            .Where(f => f.Competencia >= inicio)
            .Select(f => new { f.Competencia, f.Valor, f.Status })
            .ToListAsync(ct);

        var porMes = Enumerable.Range(0, meses)
            .Select(i => inicio.AddMonths(i))
            .Select(competencia =>
            {
                var doMes = faturas.Where(f => f.Competencia == competencia).ToList();
                return new FaturamentoMesDto(
                    competencia,
                    doMes.Where(f => f.Status == StatusMensalidade.Paga).Sum(f => f.Valor),
                    doMes.Where(f => f.Status is StatusMensalidade.Aberta or StatusMensalidade.Vencida)
                        .Sum(f => f.Valor),
                    doMes.Count(f => f.Status == StatusMensalidade.Paga),
                    doMes.Count(f => f.Status is StatusMensalidade.Aberta or StatusMensalidade.Vencida));
            })
            .ToList();

        var pendentes = await _db.Faturas
            .Where(f => f.Status == StatusMensalidade.Aberta || f.Status == StatusMensalidade.Vencida)
            .OrderBy(f => f.Vencimento)
            .Select(f => new FaturaPendenteDto(
                f.Id, f.AcademiaId, f.Academia.Nome, f.Competencia,
                f.Vencimento, f.Valor, f.Status.ToString()))
            .ToListAsync(ct);

        var ativas = await _db.Academias.CountAsync(a => a.Status == StatusAcademia.Aprovada, ct);
        var suspensas = await _db.Academias.CountAsync(a => a.Status == StatusAcademia.Suspensa, ct);

        return new FinanceiroPlataformaDto(
            porMes[^1].Recebido,
            pendentes.Where(p => p.Status == "Aberta").Sum(p => p.Valor),
            pendentes.Where(p => p.Status == "Vencida").Sum(p => p.Valor),
            ativas,
            suspensas,
            porMes,
            pendentes);
    }

    public async Task<int> GerarFaturasMensaisAsync(CancellationToken ct = default)
    {
        var hoje = _dataHora.Hoje;
        var competencia = new DateOnly(hoje.Year, hoje.Month, 1);

        var vencimento = new DateOnly(hoje.Year, hoje.Month, 10);
        if (hoje.AddDays(7) > vencimento) vencimento = hoje.AddDays(7);

        var academias = await _db.Academias
            .Where(a => a.Status == StatusAcademia.Aprovada
                        && !a.Faturas.Any(f => f.Competencia == competencia))
            .ToListAsync(ct);

        foreach (var academia in academias)
        {
            _db.Faturas.Add(new FaturaPlataforma
            {
                AcademiaId = academia.Id,
                Competencia = competencia,
                Vencimento = vencimento,
                Valor = academia.MensalidadePlataforma
            });
        }

        await _db.SaveChangesAsync(ct);
        return academias.Count;
    }

    public async Task<int> ProcessarInadimplenciaAsync(CancellationToken ct = default)
    {
        var hoje = _dataHora.Hoje;
        var limite = hoje.AddDays(-FaturaPlataforma.DiasTolerancia);

        var vencidas = await _db.Faturas
            .Where(f => f.Status == StatusMensalidade.Aberta && f.Vencimento < hoje)
            .ToListAsync(ct);
        foreach (var fatura in vencidas) fatura.MarcarVencida();

        var inadimplentes = await _db.Academias
            .Where(a => a.Status == StatusAcademia.Aprovada
                        && a.Faturas.Any(f =>
                            (f.Status == StatusMensalidade.Aberta || f.Status == StatusMensalidade.Vencida)
                            && f.Vencimento < limite))
            .ToListAsync(ct);

        foreach (var academia in inadimplentes)
            academia.Suspender(
                $"Mensalidade da plataforma Smartemia vencida há mais de {FaturaPlataforma.DiasTolerancia} dias.");

        await _db.SaveChangesAsync(ct);
        return inadimplentes.Count;
    }
}
