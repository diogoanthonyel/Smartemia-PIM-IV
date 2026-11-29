namespace Smartemia.Domain.Comum;

public static class Documentos
{
    public static bool CpfValido(string? cpf)
    {
        var d = SoDigitos(cpf);
        if (d.Length != 11 || TodosIguais(d)) return false;

        var dv1 = DigitoCpf(d, 9, 10);
        var dv2 = DigitoCpf(d, 10, 11);
        return d[9] - '0' == dv1 && d[10] - '0' == dv2;
    }

    public static bool CnpjValido(string? cnpj)
    {
        var d = SoDigitos(cnpj);
        if (d.Length != 14 || TodosIguais(d)) return false;

        int[] pesos1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] pesos2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        var dv1 = DigitoCnpj(d, pesos1);
        var dv2 = DigitoCnpj(d, pesos2);
        return d[12] - '0' == dv1 && d[13] - '0' == dv2;
    }

    private static string SoDigitos(string? valor) =>
        new((valor ?? string.Empty).Where(char.IsDigit).ToArray());

    private static bool TodosIguais(string d) => d.All(c => c == d[0]);

    private static int DigitoCpf(string d, int tamanho, int pesoInicial)
    {
        var soma = 0;
        for (var i = 0; i < tamanho; i++)
            soma += (d[i] - '0') * (pesoInicial - i);

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    private static int DigitoCnpj(string d, int[] pesos)
    {
        var soma = 0;
        for (var i = 0; i < pesos.Length; i++)
            soma += (d[i] - '0') * pesos[i];

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
