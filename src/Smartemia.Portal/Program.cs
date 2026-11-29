using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Smartemia.Domain.Enums;
using Smartemia.Portal.Components;
using Smartemia.Portal.Servicos;

var culturaBrasileira = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = culturaBrasileira;
CultureInfo.DefaultThreadCurrentUICulture = culturaBrasileira;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddHttpClient<ApiPortal>(http =>
    http.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5080"));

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

app.MapPost("/conta/entrar", async (HttpContext http, ApiPortal api) =>
{
    var form = await http.Request.ReadFormAsync();
    var email = form["email"].ToString();
    var senha = form["senha"].ToString();

    (string Token, Smartemia.Application.Dtos.UsuarioLogadoDto Usuario)? resultado;
    try
    {
        resultado = await api.LoginAsync(email, senha);
    }
    catch (ApiException ex)
    {
        return Results.Redirect($"/login?erro={Uri.EscapeDataString(ex.Message)}");
    }

    if (resultado is null ||
        resultado.Value.Usuario.Perfil is not (PerfilUsuario.Gestor or PerfilUsuario.Recepcao))
        return Results.Redirect(
            $"/login?erro={Uri.EscapeDataString("Credenciais inválidas para o painel do estabelecimento.")}");

    var usuario = resultado.Value.Usuario;

    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
        new(ClaimTypes.Name, usuario.Nome),
        new(ClaimTypes.Email, usuario.Email),
        new(ClaimTypes.Role, usuario.Perfil.ToString()),
        new("academia", usuario.NomeAcademia ?? ""),
        new(ApiPortal.ClaimToken, resultado.Value.Token)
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

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
