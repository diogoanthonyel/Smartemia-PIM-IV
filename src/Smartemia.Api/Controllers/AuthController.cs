using Microsoft.AspNetCore.Mvc;
using Smartemia.Api.Autenticacao;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    private readonly AlunoService _alunos;
    private readonly GeradorTokenJwt _tokens;

    public AuthController(AuthService auth, AlunoService alunos, GeradorTokenJwt tokens)
    {
        _auth = auth;
        _alunos = alunos;
        _tokens = tokens;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var usuario = await _auth.LoginAsync(request, ct);
        if (usuario is null)
            return Unauthorized(new { erro = "E-mail ou senha inválidos." });

        return Ok(new { token = _tokens.Gerar(usuario), usuario });
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(RegistroAlunoRequest request, CancellationToken ct)
    {
        var usuario = await _alunos.RegistrarAsync(request, ct);
        return Ok(new { token = _tokens.Gerar(usuario), usuario });
    }

    [HttpPost("alterar-senha")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> AlterarSenha(AlterarSenhaRequest request, CancellationToken ct)
    {
        var usuarioId = int.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        await _auth.AlterarSenhaAsync(usuarioId, request.SenhaAtual, request.NovaSenha, ct);
        return NoContent();
    }
}
