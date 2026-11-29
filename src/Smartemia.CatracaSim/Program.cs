using System.Net.Http.Json;
using System.Text.Json;

var apiUrl = Environment.GetEnvironmentVariable("CATRACA_API_URL") ?? "http://localhost:5080";
var chave = Environment.GetEnvironmentVariable("CATRACA_CHAVE") ?? "dev-chave-catraca-01";

var http = new HttpClient { BaseAddress = new Uri(apiUrl) };
http.DefaultRequestHeaders.Add("X-Catraca-Key", chave);

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("==========================================");
Console.WriteLine("  SMARTEMIA — Simulador de Catraca");
Console.WriteLine($"  API: {apiUrl}");
Console.WriteLine("==========================================");

if (args.Length >= 2)
{
    await PassarAsync(args[0], args[1]);
    return;
}

while (true)
{
    Console.WriteLine();
    Console.Write("QR Code lido (código dinâmico do app, ou 'sair'): ");
    var token = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(token) || token.Equals("sair", StringComparison.OrdinalIgnoreCase))
        break;

    Console.Write("Sentido [E]ntrada / [S]aída: ");
    var sentido = Console.ReadLine()?.Trim().ToUpperInvariant() == "S" ? "saida" : "entrada";

    await PassarAsync(token, sentido);
}

async Task PassarAsync(string qrConteudo, string sentido)
{
    if (!qrConteudo.StartsWith("SMT1:", StringComparison.Ordinal))
    {
        Imprimir(false, "QR Code ilegível (esperado o código dinâmico do aplicativo).");
        return;
    }

    var sentidoApi = sentido.StartsWith("s", StringComparison.OrdinalIgnoreCase) ? "Saida" : "Entrada";

    try
    {
        var resposta = await http.PostAsJsonAsync("/api/catraca/passagem",
            new { qrConteudo, sentido = sentidoApi });

        if (!resposta.IsSuccessStatusCode)
        {
            Imprimir(false, $"Catraca rejeitada pela API (HTTP {(int)resposta.StatusCode}).");
            return;
        }

        var json = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        var liberado = json.GetProperty("liberado").GetBoolean();
        var mensagem = json.GetProperty("mensagem").GetString() ?? "";
        var giros = json.TryGetProperty("giros", out var g) ? g.GetInt32() : 1;

        Imprimir(liberado, giros > 1 ? $"{mensagem} ({giros} giros)" : mensagem);
    }
    catch (HttpRequestException ex)
    {
        Imprimir(false, $"Sem comunicação com a API: {ex.Message}");
    }
}

void Imprimir(bool liberado, string mensagem)
{
    Console.ForegroundColor = liberado ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine(liberado
        ? $"  ✔ CATRACA LIBERADA  — {mensagem}"
        : $"  ✖ CATRACA TRAVADA   — {mensagem}");
    Console.ResetColor();
}
