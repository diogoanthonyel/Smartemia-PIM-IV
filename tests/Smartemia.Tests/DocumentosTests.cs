using Smartemia.Domain.Comum;

namespace Smartemia.Tests;

public class DocumentosTests
{
    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("52998224725")]
    public void Cpf_valido_e_aceito(string cpf) =>
        Assert.True(Documentos.CpfValido(cpf));

    [Theory]
    [InlineData("12345678901")]
    [InlineData("11111111111")]
    [InlineData("5299822472")]
    [InlineData("")]
    [InlineData(null)]
    public void Cpf_invalido_e_recusado(string? cpf) =>
        Assert.False(Documentos.CpfValido(cpf));

    [Theory]
    [InlineData("11.444.777/0001-61")]
    [InlineData("11444777000161")]
    public void Cnpj_valido_e_aceito(string cnpj) =>
        Assert.True(Documentos.CnpjValido(cnpj));

    [Theory]
    [InlineData("12345678000190")]
    [InlineData("00000000000000")]
    [InlineData("114447770001")]
    [InlineData("")]
    [InlineData(null)]
    public void Cnpj_invalido_e_recusado(string? cnpj) =>
        Assert.False(Documentos.CnpjValido(cnpj));
}
