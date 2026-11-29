using System.Globalization;
using System.Text;

namespace Smartemia.Domain.Comum;

public static class CodigoPix
{
    public static string GerarCopiaECola(
        string chave, string beneficiario, string cidade, decimal valor, string identificador)
    {
        var conta = Campo("00", "br.gov.bcb.pix") + Campo("01", chave);
        var adicionais = Campo("05", Normalizar(identificador, 25));

        var payload = new StringBuilder()
            .Append(Campo("00", "01"))
            .Append(Campo("26", conta))
            .Append(Campo("52", "0000"))
            .Append(Campo("53", "986"))
            .Append(Campo("54", valor.ToString("0.00", CultureInfo.InvariantCulture)))
            .Append(Campo("58", "BR"))
            .Append(Campo("59", Normalizar(beneficiario, 25)))
            .Append(Campo("60", Normalizar(cidade, 15)))
            .Append(Campo("62", adicionais))
            .Append("6304")
            .ToString();

        return payload + Crc16(payload);
    }

    private static string Campo(string id, string valor) => $"{id}{valor.Length:00}{valor}";

    private static string Normalizar(string texto, int maximo)
    {
        var semAcentos = new string(texto
            .Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .ToArray())
            .ToUpperInvariant();

        return semAcentos.Length <= maximo ? semAcentos : semAcentos[..maximo];
    }

    private static string Crc16(string payload)
    {
        ushort crc = 0xFFFF;

        foreach (var octeto in Encoding.UTF8.GetBytes(payload))
        {
            crc ^= (ushort)(octeto << 8);
            for (var bit = 0; bit < 8; bit++)
                crc = (crc & 0x8000) != 0 ? (ushort)((crc << 1) ^ 0x1021) : (ushort)(crc << 1);
        }

        return crc.ToString("X4");
    }
}
