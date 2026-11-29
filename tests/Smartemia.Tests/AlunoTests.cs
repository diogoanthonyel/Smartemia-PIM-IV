using Smartemia.Domain.Entidades;

namespace Smartemia.Tests;

public class AlunoTests
{
    [Fact]
    public void RenovarQrToken_gera_token_diferente()
    {
        var aluno = new Aluno { Nome = "Maria" };
        var original = aluno.QrToken;

        aluno.RenovarQrToken();

        Assert.NotEqual(original, aluno.QrToken);
    }

    [Fact]
    public void AssinaturaVigente_ignora_canceladas_e_pega_a_mais_recente()
    {
        var aluno = new Aluno { Nome = "Maria" };

        var antiga = new Assinatura { InicioEm = new DateTime(2026, 1, 1) };
        antiga.Cancelar(new DateTime(2026, 6, 1));

        var atual = new Assinatura { InicioEm = new DateTime(2026, 7, 1) };

        aluno.Assinaturas.AddRange([antiga, atual]);

        Assert.Same(atual, aluno.AssinaturaVigente());
    }

    [Fact]
    public void AssinaturaVigente_retorna_null_sem_assinaturas_validas()
    {
        var aluno = new Aluno { Nome = "Maria" };
        var cancelada = new Assinatura { InicioEm = new DateTime(2026, 1, 1) };
        cancelada.Cancelar(new DateTime(2026, 2, 1));
        aluno.Assinaturas.Add(cancelada);

        Assert.Null(aluno.AssinaturaVigente());
    }
}
