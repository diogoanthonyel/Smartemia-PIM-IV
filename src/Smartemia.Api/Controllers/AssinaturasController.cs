using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smartemia.Api.Autenticacao;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/assinaturas")]
public class AssinaturasController : ControllerBase
{
    private readonly AssinaturaService _assinaturas;

    public AssinaturasController(AssinaturaService assinaturas) => _assinaturas = assinaturas;

    [HttpPost]
    [Authorize(Roles = "Aluno")]
    public async Task<ActionResult<AssinaturaDto>> Assinar(AssinarPlanoRequest request, CancellationToken ct)
    {
        var alunoId = User.AlunoId();
        if (alunoId is null) return Forbid();

        return Ok(await _assinaturas.AssinarAsync(alunoId.Value, request.PlanoId, ct));
    }

    [HttpPost("minha/cancelar")]
    [Authorize(Roles = "Aluno")]
    public async Task<IActionResult> CancelarMinha(CancellationToken ct)
    {
        var alunoId = User.AlunoId();
        if (alunoId is null) return Forbid();

        await _assinaturas.CancelarMinhaAsync(alunoId.Value, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/cancelar")]
    [Authorize(Roles = "Gestor")]
    public async Task<IActionResult> Cancelar(int id, CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        await _assinaturas.CancelarAsync(id, academiaId, ct);
        return NoContent();
    }
}
