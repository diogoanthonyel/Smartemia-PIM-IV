using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Application.Dtos;
using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Application.Servicos;

public class PagamentoService
{
    private readonly IApplicationDbContext _db;
    private readonly IDataHora _dataHora;

    public PagamentoService(IApplicationDbContext db, IDataHora dataHora)
    {
        _db = db;
        _dataHora = dataHora;
    }

    public async Task<MensalidadeDto> PagarAsync(
        int mensalidadeId, int? alunoId, string formaPagamento,
        int? academiaId = null, CancellationToken ct = default)
    {
        var mensalidade = await _db.Mensalidades
            .Include(m => m.Assinatura).ThenInclude(s => s.Mensalidades)
            .Include(m => m.Assinatura).ThenInclude(s => s.Aluno)
            .FirstOrDefaultAsync(m => m.Id == mensalidadeId, ct)
            ?? throw new RegraDeNegocioException("Mensalidade não encontrada.");

        if (alunoId is not null && mensalidade.Assinatura.AlunoId != alunoId)
            throw new RegraDeNegocioException("Esta mensalidade não pertence ao aluno autenticado.");

        if (academiaId is not null && mensalidade.Assinatura.Aluno.AcademiaId != academiaId)
            throw new RegraDeNegocioException("Esta mensalidade não pertence a um aluno desta academia.");

        mensalidade.RegistrarPagamento(_dataHora.Agora, formaPagamento);

        if (!mensalidade.Assinatura.TemPendenciaFinanceira())
            mensalidade.Assinatura.Desbloquear();

        await _db.SaveChangesAsync(ct);

        return new MensalidadeDto(
            mensalidade.Id, mensalidade.Competencia, mensalidade.Vencimento,
            mensalidade.Valor, mensalidade.Status.ToString(), mensalidade.PagaEm);
    }

    public async Task<PixMensalidadeDto> GerarPixAsync(
        int mensalidadeId, int? alunoId, int? academiaId = null, CancellationToken ct = default)
    {
        var mensalidade = await _db.Mensalidades
            .Include(m => m.Assinatura).ThenInclude(s => s.Aluno).ThenInclude(a => a.Academia)
            .FirstOrDefaultAsync(m => m.Id == mensalidadeId, ct)
            ?? throw new RegraDeNegocioException("Mensalidade não encontrada.");

        if (alunoId is not null && mensalidade.Assinatura.AlunoId != alunoId)
            throw new RegraDeNegocioException("Esta mensalidade não pertence ao aluno autenticado.");

        if (academiaId is not null && mensalidade.Assinatura.Aluno.AcademiaId != academiaId)
            throw new RegraDeNegocioException("Esta mensalidade não pertence a um aluno desta academia.");

        if (mensalidade.Status is StatusMensalidade.Paga or StatusMensalidade.Cancelada)
            throw new RegraDeNegocioException("Esta mensalidade não está em aberto.");

        var academia = mensalidade.Assinatura.Aluno.Academia;

        var codigo = Domain.Comum.CodigoPix.GerarCopiaECola(
            academia.EmailContato, academia.Nome, academia.Cidade,
            mensalidade.Valor, $"SMT{mensalidade.Id:D8}");

        return new PixMensalidadeDto(
            mensalidade.Id, mensalidade.Valor, mensalidade.Vencimento,
            academia.EmailContato, academia.Nome, codigo);
    }
}
