using Smartemia.Domain.Entidades;

namespace Smartemia.Tests;

public class PlanoTests
{
    [Fact]
    public void Plano_livre_sempre_permite_entrada()
    {
        var livre = new Plano { Nome = "Livre", AcessosPorSemana = null };

        Assert.True(livre.PermiteNovaEntrada(diasTreinadosNaSemana: 7, jaTreinouHoje: false));
    }

    [Fact]
    public void Plano_1x_bloqueia_o_segundo_dia_na_semana()
    {
        var essencial = new Plano { Nome = "Essencial", AcessosPorSemana = 1 };

        Assert.True(essencial.PermiteNovaEntrada(0, jaTreinouHoje: false));
        Assert.False(essencial.PermiteNovaEntrada(1, jaTreinouHoje: false));
    }

    [Fact]
    public void Reentrada_no_mesmo_dia_e_sempre_permitida()
    {
        var essencial = new Plano { Nome = "Essencial", AcessosPorSemana = 1 };

        Assert.True(essencial.PermiteNovaEntrada(1, jaTreinouHoje: true));
    }

    [Fact]
    public void Plano_2x_permite_dois_dias_e_bloqueia_o_terceiro()
    {
        var equilibrio = new Plano { Nome = "Equilíbrio", AcessosPorSemana = 2 };

        Assert.True(equilibrio.PermiteNovaEntrada(1, jaTreinouHoje: false));
        Assert.False(equilibrio.PermiteNovaEntrada(2, jaTreinouHoje: false));
    }
}
