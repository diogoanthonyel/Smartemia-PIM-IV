using System.Text;
using Smartemia.Domain.Comum;

namespace Smartemia.Tests;

public class CodigoPixTests
{
    [Fact]
    public void Gera_payload_no_padrao_emv_do_banco_central()
    {
        var codigo = CodigoPix.GerarCopiaECola(
            "contato@academiapulso.com.br", "Academia Pulso", "Araçatuba", 109.90m, "SMT00000042");

        Assert.StartsWith("000201", codigo);
        Assert.Contains("br.gov.bcb.pix", codigo);
        Assert.Contains("contato@academiapulso.com.br", codigo);
        Assert.Contains("5406109.90", codigo);
        Assert.Contains("5802BR", codigo);
        Assert.Contains("ACADEMIA PULSO", codigo);
        Assert.Contains("ARACATUBA", codigo);
        Assert.Contains("SMT00000042", codigo);
    }

    [Fact]
    public void Crc16_do_final_do_payload_confere()
    {
        var codigo = CodigoPix.GerarCopiaECola(
            "pix@teste.com.br", "Teste", "Sao Paulo", 59.90m, "SMT1");

        var payload = codigo[..^4];
        var esperado = Crc16(payload);

        Assert.Equal(esperado, codigo[^4..]);
    }

    [Fact]
    public void Mesmos_dados_geram_o_mesmo_codigo()
    {
        var a = CodigoPix.GerarCopiaECola("pix@teste.com.br", "Teste", "Cidade", 10m, "X");
        var b = CodigoPix.GerarCopiaECola("pix@teste.com.br", "Teste", "Cidade", 10m, "X");

        Assert.Equal(a, b);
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
