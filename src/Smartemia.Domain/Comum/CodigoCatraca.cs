using System.Security.Cryptography;
using System.Text;

namespace Smartemia.Domain.Comum;

public static class CodigoCatraca
{
    public const int DuracaoJanelaSegundos = 30;
    public const string Prefixo = "SMT1";

    public static long Janela(DateTime utc) =>
        (long)(utc - DateTime.UnixEpoch).TotalSeconds / DuracaoJanelaSegundos;

    public static string Calcular(Guid segredo, long janela, bool comAmigo)
    {
        var chave = Encoding.UTF8.GetBytes(segredo.ToString("D").ToLowerInvariant());
        var mensagem = Encoding.UTF8.GetBytes($"{janela}:{(comAmigo ? 1 : 0)}");

        var hash = HMACSHA256.HashData(chave, mensagem);

        var offset = hash[^1] & 0x0F;
        var valor = ((hash[offset] & 0x7F) << 24)
                    | (hash[offset + 1] << 16)
                    | (hash[offset + 2] << 8)
                    | hash[offset + 3];

        return (valor % 100_000_000).ToString("D8");
    }

    public static string GerarConteudo(int alunoId, Guid segredo, long janela, bool comAmigo) =>
        $"{Prefixo}:{alunoId}:{(comAmigo ? 1 : 0)}:{Calcular(segredo, janela, comAmigo)}";

    public static bool TentarInterpretar(
        string? conteudo, out int alunoId, out bool comAmigo, out string codigo)
    {
        alunoId = 0;
        comAmigo = false;
        codigo = string.Empty;

        if (string.IsNullOrWhiteSpace(conteudo)) return false;

        var partes = conteudo.Trim().Split(':');
        if (partes.Length != 4 || partes[0] != Prefixo) return false;
        if (!int.TryParse(partes[1], out alunoId) || alunoId <= 0) return false;
        if (partes[2] is not ("0" or "1")) return false;
        if (partes[3].Length != 8 || !partes[3].All(char.IsDigit)) return false;

        comAmigo = partes[2] == "1";
        codigo = partes[3];
        return true;
    }

    public static bool Validar(
        Guid segredo, long janelaAtual, bool comAmigo, string codigo,
        out long janelaAceita)
    {
        for (var j = janelaAtual - 1; j <= janelaAtual + 1; j++)
        {
            var esperado = Calcular(segredo, j, comAmigo);
            if (CryptographicOperations.FixedTimeEquals(
                    Encoding.ASCII.GetBytes(esperado), Encoding.ASCII.GetBytes(codigo)))
            {
                janelaAceita = j;
                return true;
            }
        }

        janelaAceita = 0;
        return false;
    }
}
