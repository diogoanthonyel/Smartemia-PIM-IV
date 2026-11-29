using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components.Authorization;
using Smartemia.Application.Dtos;

namespace Smartemia.Portal.Servicos;

public class ApiException : Exception
{
    public ApiException(string mensagem) : base(mensagem) { }
}

public class ApiPortal
{
    public const string ClaimToken = "apitoken";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _http;
    private readonly AuthenticationStateProvider _autenticacao;

    public ApiPortal(HttpClient http, AuthenticationStateProvider autenticacao)
    {
        _http = http;
        _autenticacao = autenticacao;
    }

    private async Task AnexarTokenAsync()
    {
        var estado = await _autenticacao.GetAuthenticationStateAsync();
        var token = estado.User.FindFirstValue(ClaimToken);
        _http.DefaultRequestHeaders.Authorization =
            token is null ? null : new AuthenticationHeaderValue("Bearer", token);
    }

    private static async Task<T> LerAsync<T>(HttpResponseMessage resposta)
    {
        if (resposta.IsSuccessStatusCode)
            return (await resposta.Content.ReadFromJsonAsync<T>(Json))!;

        string mensagem;
        try
        {
            var corpo = await resposta.Content.ReadFromJsonAsync<JsonElement>(Json);
            mensagem = corpo.TryGetProperty("erro", out var erro)
                ? erro.GetString() ?? "Erro na API."
                : $"Erro na API (HTTP {(int)resposta.StatusCode}).";
        }
        catch
        {
            mensagem = $"Erro na API (HTTP {(int)resposta.StatusCode}).";
        }

        throw new ApiException(mensagem);
    }

    private async Task<T> GetAsync<T>(string caminho)
    {
        await AnexarTokenAsync();
        return await LerAsync<T>(await _http.GetAsync(caminho));
    }

    private async Task<T> PostAsync<T>(string caminho, object? corpo = null)
    {
        await AnexarTokenAsync();
        return await LerAsync<T>(await _http.PostAsJsonAsync(caminho, corpo ?? new { }, Json));
    }

    private async Task PostAsync(string caminho, object? corpo = null)
    {
        await AnexarTokenAsync();
        var resposta = await _http.PostAsJsonAsync(caminho, corpo ?? new { }, Json);
        if (!resposta.IsSuccessStatusCode) await LerAsync<JsonElement>(resposta);
    }

    public async Task<(string Token, UsuarioLogadoDto Usuario)?> LoginAsync(string email, string senha)
    {
        var resposta = await _http.PostAsJsonAsync(
            "/api/auth/login", new LoginRequest(email, senha), Json);

        if (resposta.StatusCode == System.Net.HttpStatusCode.Unauthorized) return null;

        var corpo = await LerAsync<JsonElement>(resposta);
        var token = corpo.GetProperty("token").GetString()!;
        var usuario = corpo.GetProperty("usuario").Deserialize<UsuarioLogadoDto>(Json)!;
        return (token, usuario);
    }

    public Task<List<PresenteDto>> PresentesAsync() =>
        GetAsync<List<PresenteDto>>("/api/dashboard/presentes");

    public Task<FluxoDiaDto> FluxoDiaAsync() =>
        GetAsync<FluxoDiaDto>("/api/dashboard/fluxo-dia");

    public Task<List<RegistroAcessoDto>> HistoricoAsync(
        DateOnly? de, DateOnly? ate, string? aluno, bool apenasNegados)
    {
        var query = new List<string>();
        if (de is not null) query.Add($"de={de:yyyy-MM-dd}");
        if (ate is not null) query.Add($"ate={ate:yyyy-MM-dd}");
        if (!string.IsNullOrWhiteSpace(aluno)) query.Add($"aluno={Uri.EscapeDataString(aluno)}");
        if (apenasNegados) query.Add("apenasNegados=true");

        var sufixo = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return GetAsync<List<RegistroAcessoDto>>($"/api/dashboard/historico{sufixo}");
    }

    public Task<List<AlunoDto>> AlunosAsync() => GetAsync<List<AlunoDto>>("/api/alunos");

    public Task<MeuPerfilDto> AlunoDetalheAsync(int alunoId) =>
        GetAsync<MeuPerfilDto>($"/api/alunos/{alunoId}");

    public Task PagarMensalidadeAsync(int mensalidadeId) =>
        PostAsync($"/api/mensalidades/{mensalidadeId}/pagar",
            new PagarMensalidadeRequest("Dinheiro (recepção)"));

    public Task CancelarAssinaturaAsync(int assinaturaId) =>
        PostAsync($"/api/assinaturas/{assinaturaId}/cancelar");

    public Task<List<FuncionarioDto>> FuncionariosAsync() =>
        GetAsync<List<FuncionarioDto>>("/api/funcionarios");

    public Task<FuncionarioDto> CriarFuncionarioAsync(CriarFuncionarioRequest request) =>
        PostAsync<FuncionarioDto>("/api/funcionarios", request);

    public Task AlternarFuncionarioAsync(int usuarioId) =>
        PostAsync($"/api/funcionarios/{usuarioId}/alternar-ativo");

    public Task<List<PlanoDto>> PlanosAsync() => GetAsync<List<PlanoDto>>("/api/planos");

    public Task<List<FaturaDto>> FaturasAsync() => GetAsync<List<FaturaDto>>("/api/faturas");

    public Task<FaturaDto> PagarFaturaAsync(int faturaId) =>
        PostAsync<FaturaDto>($"/api/faturas/{faturaId}/pagar");

    public Task<EstatisticasAcademiaDto> EstatisticasAsync(int dias = 30) =>
        GetAsync<EstatisticasAcademiaDto>($"/api/dashboard/estatisticas?dias={dias}");

    public Task<FaturamentoDto> FaturamentoAsync(int meses = 12) =>
        GetAsync<FaturamentoDto>($"/api/dashboard/faturamento?meses={meses}");

    public Task<PlanoDto> CriarPlanoAsync(CriarPlanoRequest request) =>
        PostAsync<PlanoDto>("/api/planos", request);

    public Task DesativarPlanoAsync(int planoId) =>
        PostAsync($"/api/planos/{planoId}/desativar");
}
