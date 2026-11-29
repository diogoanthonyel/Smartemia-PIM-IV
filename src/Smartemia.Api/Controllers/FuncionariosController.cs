using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smartemia.Api.Autenticacao;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/funcionarios")]
[Authorize(Roles = "Gestor")]
public class FuncionariosController : ControllerBase
{
    private readonly FuncionarioService _funcionarios;

    public FuncionariosController(FuncionarioService funcionarios) =>
        _funcionarios = funcionarios;

    [HttpGet]
    public async Task<ActionResult<List<FuncionarioDto>>> Listar(CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _funcionarios.ListarAsync(academiaId.Value, ct));
    }

    [HttpPost]
    public async Task<ActionResult<FuncionarioDto>> Criar(
        CriarFuncionarioRequest request, CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _funcionarios.CriarAsync(academiaId.Value, request, ct));
    }

    [HttpPost("{id:int}/alternar-ativo")]
    public async Task<IActionResult> AlternarAtivo(int id, CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        await _funcionarios.AlternarAtivoAsync(academiaId.Value, id, ct);
        return NoContent();
    }
}
