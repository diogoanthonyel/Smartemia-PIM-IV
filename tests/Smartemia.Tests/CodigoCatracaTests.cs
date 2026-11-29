using Smartemia.Domain.Comum;

namespace Smartemia.Tests;

public class CodigoCatracaTests
{
    private static readonly Guid Segredo = Guid.Parse("fd2b7094-1db5-41ce-8513-917a10342bfe");

    [Fact]
    public void Mesmo_segredo_janela_e_flag_geram_o_mesmo_codigo()
    {
        var a = CodigoCatraca.Calcular(Segredo, 59_000_000, comAmigo: false);
        var b = CodigoCatraca.Calcular(Segredo, 59_000_000, comAmigo: false);

        Assert.Equal(a, b);
        Assert.Equal(8, a.Length);
        Assert.All(a, c => Assert.True(char.IsDigit(c)));
    }

    [Fact]
    public void Vetores_de_referencia_cruzada_com_o_aplicativo()
    {
        Assert.Equal("15574275", CodigoCatraca.Calcular(Segredo, 59_000_000, false));
        Assert.Equal("48311537", CodigoCatraca.Calcular(Segredo, 59_000_000, true));
        Assert.Equal("76934904", CodigoCatraca.Calcular(Segredo, 59_000_001, false));
    }

    [Fact]
    public void Janelas_diferentes_geram_codigos_diferentes()
    {
        var a = CodigoCatraca.Calcular(Segredo, 59_000_000, false);
        var b = CodigoCatraca.Calcular(Segredo, 59_000_001, false);

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Flag_do_amigo_muda_o_codigo()
    {
        var sem = CodigoCatraca.Calcular(Segredo, 59_000_000, comAmigo: false);
        var com = CodigoCatraca.Calcular(Segredo, 59_000_000, comAmigo: true);

        Assert.NotEqual(sem, com);
    }

    [Fact]
    public void Validar_aceita_janela_atual_e_vizinhas()
    {
        var codigo = CodigoCatraca.Calcular(Segredo, 59_000_000, false);

        Assert.True(CodigoCatraca.Validar(Segredo, 59_000_000, false, codigo, out var j0));
        Assert.True(CodigoCatraca.Validar(Segredo, 59_000_001, false, codigo, out _));
        Assert.True(CodigoCatraca.Validar(Segredo, 58_999_999, false, codigo, out _));
        Assert.Equal(59_000_000, j0);
    }

    [Fact]
    public void Validar_recusa_codigo_expirado_ou_de_outra_flag()
    {
        var codigo = CodigoCatraca.Calcular(Segredo, 59_000_000, false);

        Assert.False(CodigoCatraca.Validar(Segredo, 59_000_005, false, codigo, out _));
        Assert.False(CodigoCatraca.Validar(Segredo, 59_000_000, true, codigo, out _));
    }

    [Fact]
    public void Conteudo_do_qr_e_interpretado_corretamente()
    {
        var conteudo = CodigoCatraca.GerarConteudo(42, Segredo, 59_000_000, comAmigo: true);

        Assert.True(CodigoCatraca.TentarInterpretar(conteudo, out var alunoId, out var amigo, out var codigo));
        Assert.Equal(42, alunoId);
        Assert.True(amigo);
        Assert.Equal(CodigoCatraca.Calcular(Segredo, 59_000_000, true), codigo);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("fd2b7094-1db5-41ce-8513-917a10342bfe")]
    [InlineData("SMT1:abc:1:12345678")]
    [InlineData("SMT1:42:2:12345678")]
    [InlineData("SMT1:42:1:1234")]
    public void Conteudos_invalidos_sao_recusados(string? conteudo) =>
        Assert.False(CodigoCatraca.TentarInterpretar(conteudo, out _, out _, out _));
}
