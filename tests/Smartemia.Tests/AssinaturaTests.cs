using Smartemia.Domain.Entidades;
using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Tests;

public class AssinaturaTests
{
    private static readonly DateTime Agora = new(2026, 11, 10, 8, 0, 0);

    private static Assinatura NovaAssinatura(DateOnly vencimento, StatusMensalidade status = StatusMensalidade.Aberta)
    {
        var assinatura = new Assinatura { InicioEm = Agora.AddMonths(-1) };
        var mensalidade = new Mensalidade
        {
            Competencia = new DateOnly(vencimento.Year, vencimento.Month, 1),
            Vencimento = vencimento,
            Valor = 119.90m
        };
        if (status == StatusMensalidade.Paga)
            mensalidade.RegistrarPagamento(Agora, "Pix");
        if (status == StatusMensalidade.Vencida)
            mensalidade.MarcarVencida();

        assinatura.Mensalidades.Add(mensalidade);
        return assinatura;
    }

    [Fact]
    public void PodeAcessar_quando_ativa_e_mensalidade_em_dia()
    {
        var assinatura = NovaAssinatura(DateOnly.FromDateTime(Agora).AddDays(5));

        Assert.True(assinatura.PodeAcessar(Agora));
    }

    [Fact]
    public void PodeAcessar_dentro_da_tolerancia_mesmo_vencida()
    {
        var assinatura = NovaAssinatura(DateOnly.FromDateTime(Agora).AddDays(-3));

        Assert.True(assinatura.PodeAcessar(Agora));
        Assert.False(assinatura.EstaInadimplente(Agora));
    }

    [Fact]
    public void NaoPodeAcessar_apos_tolerancia()
    {
        var assinatura = NovaAssinatura(DateOnly.FromDateTime(Agora).AddDays(-6));

        Assert.True(assinatura.EstaInadimplente(Agora));
        Assert.False(assinatura.PodeAcessar(Agora));
    }

    [Fact]
    public void Mensalidade_paga_nunca_gera_inadimplencia()
    {
        var assinatura = NovaAssinatura(
            DateOnly.FromDateTime(Agora).AddDays(-30), StatusMensalidade.Paga);

        Assert.False(assinatura.EstaInadimplente(Agora));
        Assert.True(assinatura.PodeAcessar(Agora));
    }

    [Fact]
    public void Bloquear_muda_status_e_registra_motivo()
    {
        var assinatura = NovaAssinatura(DateOnly.FromDateTime(Agora));

        assinatura.Bloquear("Teste de bloqueio", Agora);

        Assert.Equal(StatusAssinatura.Bloqueada, assinatura.Status);
        Assert.Equal(Agora, assinatura.BloqueadaEm);
        Assert.Equal("Teste de bloqueio", assinatura.MotivoBloqueio);
        Assert.False(assinatura.PodeAcessar(Agora));
    }

    [Fact]
    public void Desbloquear_reativa_e_limpa_motivo()
    {
        var assinatura = NovaAssinatura(DateOnly.FromDateTime(Agora));
        assinatura.Bloquear("Atraso", Agora);

        assinatura.Desbloquear();

        Assert.Equal(StatusAssinatura.Ativa, assinatura.Status);
        Assert.Null(assinatura.BloqueadaEm);
        Assert.Null(assinatura.MotivoBloqueio);
    }

    [Fact]
    public void Cancelar_cancela_tambem_as_mensalidades_pendentes()
    {
        var assinatura = NovaAssinatura(DateOnly.FromDateTime(Agora).AddDays(10));

        assinatura.Cancelar(Agora);

        Assert.Equal(StatusAssinatura.Cancelada, assinatura.Status);
        Assert.All(assinatura.Mensalidades,
            m => Assert.Equal(StatusMensalidade.Cancelada, m.Status));
    }

    [Fact]
    public void Bloquear_assinatura_cancelada_lanca_excecao()
    {
        var assinatura = NovaAssinatura(DateOnly.FromDateTime(Agora));
        assinatura.Cancelar(Agora);

        Assert.Throws<RegraDeNegocioException>(() => assinatura.Bloquear("x", Agora));
    }

    [Fact]
    public void Assinatura_aguardando_pagamento_nao_pode_acessar()
    {
        var assinatura = NovaAssinatura(DateOnly.FromDateTime(Agora));

        assinatura.AguardarPagamento();

        Assert.Equal(StatusAssinatura.AguardandoPagamento, assinatura.Status);
        Assert.False(assinatura.PodeAcessar(Agora));
    }

    [Fact]
    public void Desbloquear_ativa_assinatura_que_aguardava_pagamento()
    {
        var assinatura = NovaAssinatura(DateOnly.FromDateTime(Agora));
        assinatura.AguardarPagamento();

        assinatura.Desbloquear();

        Assert.Equal(StatusAssinatura.Ativa, assinatura.Status);
        Assert.True(assinatura.PodeAcessar(Agora));
    }

    [Fact]
    public void AguardarPagamento_em_assinatura_cancelada_lanca_excecao()
    {
        var assinatura = NovaAssinatura(DateOnly.FromDateTime(Agora));
        assinatura.Cancelar(Agora);

        Assert.Throws<RegraDeNegocioException>(() => assinatura.AguardarPagamento());
    }
}
