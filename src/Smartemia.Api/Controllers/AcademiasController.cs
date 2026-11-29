using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;
using Smartemia.Domain.Enums;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/academias")]
public class AcademiasController : ControllerBase
{
    private readonly AcademiaService _academias;

    public AcademiasController(AcademiaService academias) => _academias = academias;

    [HttpPost]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth")]
    public async Task<ActionResult<AcademiaDto>> Cadastrar(
        CadastroAcademiaRequest request, CancellationToken ct) =>
        Ok(await _academias.CadastrarAsync(request, ct));

    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public Task<List<AcademiaDto>> Listar(
        [FromQuery] StatusAcademia? status, CancellationToken ct) =>
        _academias.ListarAsync(status, ct);

    [HttpGet("metricas")]
    [Authorize(Roles = "Administrador")]
    public Task<List<AcademiaMetricasDto>> Metricas(CancellationToken ct) =>
        _academias.MetricasAsync(ct);

    [HttpPost("{id:int}/aprovar")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Aprovar(int id, CancellationToken ct)
    {
        var chaveCatraca = await _academias.AprovarAsync(id, ct);
        return Ok(new { mensagem = "Academia aprovada.", chaveCatraca });
    }

    [HttpPost("{id:int}/rejeitar")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Rejeitar(
        int id, RejeitarAcademiaRequest request, CancellationToken ct)
    {
        await _academias.RejeitarAsync(id, request.Motivo, ct);
        return NoContent();
    }
}
