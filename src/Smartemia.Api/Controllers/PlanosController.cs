using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smartemia.Api.Autenticacao;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/planos")]
public class PlanosController : ControllerBase
{
    private readonly AssinaturaService _assinaturas;

    public PlanosController(AssinaturaService assinaturas) => _assinaturas = assinaturas;

    [HttpGet]
    public async Task<ActionResult<List<PlanoDto>>> Listar(
        [FromQuery] int? academiaId, CancellationToken ct)
    {
        var id = User.AcademiaId() ?? academiaId;
        if (id is null)
            return BadRequest(new { erro = "Informe a academia (?academiaId=)." });

        return Ok(await _assinaturas.ListarPlanosAsync(id.Value, ct));
    }

    [HttpPost]
    [Authorize(Roles = "Gestor")]
    public async Task<ActionResult<PlanoDto>> Criar(CriarPlanoRequest request, CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _assinaturas.CriarPlanoAsync(academiaId.Value, request, ct));
    }

    [HttpPost("{id:int}/desativar")]
    [Authorize(Roles = "Gestor")]
    public async Task<IActionResult> Desativar(int id, CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        await _assinaturas.DesativarPlanoAsync(academiaId.Value, id, ct);
        return NoContent();
    }
}
