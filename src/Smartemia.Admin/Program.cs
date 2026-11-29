using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Smartemia.Admin.Components;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;
using Smartemia.Domain.Enums;
using Smartemia.Infrastructure;

var culturaBrasileira = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = culturaBrasileira;
CultureInfo.DefaultThreadCurrentUICulture = culturaBrasileira;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSmartemia(builder.Configuration);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapPost("/conta/entrar", async (HttpContext http, AuthService auth) =>
{
    var form = await http.Request.ReadFormAsync();
    var email = form["email"].ToString();
    var senha = form["senha"].ToString();

    UsuarioLogadoDto? usuario;
    try
    {
        usuario = await auth.LoginAsync(new LoginRequest(email, senha));
    }
    catch (Smartemia.Domain.Excecoes.RegraDeNegocioException)
    {
        return Results.Redirect("/login?erro=1");
    }

    if (usuario is null || usuario.Perfil != PerfilUsuario.Administrador)
        return Results.Redirect("/login?erro=1");

    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
        new(ClaimTypes.Name, usuario.Nome),
        new(ClaimTypes.Email, usuario.Email),
        new(ClaimTypes.Role, usuario.Perfil.ToString())
    };

    var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await http.SignInAsync(new ClaimsPrincipal(identidade));

    return Results.Redirect("/");
}).DisableAntiforgery();

app.MapGet("/conta/sair", async (HttpContext http) =>
{
    await http.SignOutAsync();
    return Results.Redirect("/login");
});

static IResult Csv(string conteudo, string nomeArquivo)
{
    var bytes = System.Text.Encoding.UTF8.GetPreamble()
        .Concat(System.Text.Encoding.UTF8.GetBytes(conteudo))
        .ToArray();
    return Results.File(bytes, "text/csv", nomeArquivo);
}

static string CampoCsv(string? valor) =>
    valor is null ? "" : $"\"{valor.Replace("\"", "\"\"")}\"";

app.MapGet("/exportar/alunos/{academiaId:int}",
    async (int academiaId, AlunoService alunos) =>
{
    var lista = await alunos.ListarAsync(academiaId);

    var sb = new System.Text.StringBuilder();
    sb.AppendLine("Nome;CPF;Email;Telefone;Ativo;Plano;SituacaoAssinatura");
    foreach (var a in lista)
        sb.AppendLine(string.Join(';',
            CampoCsv(a.Nome), a.Cpf, CampoCsv(a.Email), CampoCsv(a.Telefone),
            a.Ativo ? "Sim" : "Nao", CampoCsv(a.PlanoAtual), CampoCsv(a.StatusAssinatura)));

    return Csv(sb.ToString(), $"alunos_academia_{academiaId}.csv");
}).RequireAuthorization();

app.MapGet("/exportar/acessos/{academiaId:int}",
    async (int academiaId, DateOnly? de, DateOnly? ate, DashboardService dashboard) =>
{
    var registros = await dashboard.HistoricoAsync(
        academiaId, de, ate, limite: 50_000);

    var sb = new System.Text.StringBuilder();
    sb.AppendLine("DataHora;Aluno;Catraca;Sentido;Resultado;Motivo");
    foreach (var r in registros)
        sb.AppendLine(string.Join(';',
            r.DataHora.ToString("yyyy-MM-dd HH:mm:ss"), CampoCsv(r.Aluno),
            r.Catraca, r.Sentido, r.Resultado, CampoCsv(r.Motivo)));

    return Csv(sb.ToString(), $"acessos_academia_{academiaId}.csv");
}).RequireAuthorization();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
