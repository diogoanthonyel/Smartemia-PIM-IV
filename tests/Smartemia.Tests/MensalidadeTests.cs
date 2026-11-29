using Smartemia.Domain.Entidades;
using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Tests;

public class MensalidadeTests
{
    private static readonly DateTime Agora = new(2026, 11, 10, 8, 0, 0);

    private static Mensalidade Nova() => new()
    {
        Competencia = new DateOnly(2026, 11, 1),
        Vencimento = new DateOnly(2026, 11, 10),
        Valor = 99.90m
    };

    [Fact]
    public void RegistrarPagamento_marca_paga_com_data_e_forma()
    {
        var mensalidade = Nova();

        mensalidade.RegistrarPagamento(Agora, "Pix");

        Assert.Equal(StatusMensalidade.Paga, mensalidade.Status);
        Assert.Equal(Agora, mensalidade.PagaEm);
        Assert.Equal("Pix", mensalidade.FormaPagamento);
    }

    [Fact]
    public void Pagar_duas_vezes_lanca_excecao()
    {
        var mensalidade = Nova();
        mensalidade.RegistrarPagamento(Agora, "Pix");

        Assert.Throws<RegraDeNegocioException>(
            () => mensalidade.RegistrarPagamento(Agora, "Cartão"));
    }

    [Fact]
    public void Pagar_mensalidade_cancelada_lanca_excecao()
    {
        var mensalidade = Nova();
        mensalidade.Cancelar();

        Assert.Throws<RegraDeNegocioException>(
            () => mensalidade.RegistrarPagamento(Agora, "Pix"));
    }

    [Fact]
    public void MarcarVencida_so_afeta_mensalidade_aberta()
    {
        var aberta = Nova();
        aberta.MarcarVencida();
        Assert.Equal(StatusMensalidade.Vencida, aberta.Status);

        var paga = Nova();
        paga.RegistrarPagamento(Agora, "Pix");
        paga.MarcarVencida();
        Assert.Equal(StatusMensalidade.Paga, paga.Status);
    }

    [Fact]
    public void Cancelar_nao_afeta_mensalidade_paga()
    {
        var paga = Nova();
        paga.RegistrarPagamento(Agora, "Pix");

        paga.Cancelar();

        Assert.Equal(StatusMensalidade.Paga, paga.Status);
    }
}
