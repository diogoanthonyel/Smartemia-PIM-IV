using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Domain.Entidades;

public class Mensalidade
{
    public int Id { get; set; }
    public int AssinaturaId { get; set; }
    public Assinatura Assinatura { get; set; } = null!;

    public DateOnly Competencia { get; set; }

    public DateOnly Vencimento { get; set; }
    public decimal Valor { get; set; }
    public StatusMensalidade Status { get; private set; } = StatusMensalidade.Aberta;
    public DateTime? PagaEm { get; private set; }
    public string? FormaPagamento { get; private set; }

    public void RegistrarPagamento(DateTime quando, string formaPagamento)
    {
        if (Status == StatusMensalidade.Paga)
            throw new RegraDeNegocioException("Mensalidade já está paga.");
        if (Status == StatusMensalidade.Cancelada)
            throw new RegraDeNegocioException("Mensalidade cancelada não pode ser paga.");

        Status = StatusMensalidade.Paga;
        PagaEm = quando;
        FormaPagamento = formaPagamento;
    }

    public void MarcarVencida()
    {
        if (Status == StatusMensalidade.Aberta)
            Status = StatusMensalidade.Vencida;
    }

    public void Cancelar()
    {
        if (Status != StatusMensalidade.Paga)
            Status = StatusMensalidade.Cancelada;
    }
}
