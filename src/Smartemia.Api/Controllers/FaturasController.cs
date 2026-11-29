using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smartemia.Api.Autenticacao;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/faturas")]
[Authorize(Roles = "Gestor")]
public class FaturasController : ControllerBase
{
    private readonly FaturaService _faturas;

    public FaturasController(FaturaService faturas) => _faturas = faturas;

    [HttpGet]
    public async Task<ActionResult<List<FaturaDto>>> Listar(CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _faturas.ListarAsync(academiaId.Value, ct));
    }

    [HttpPost("{id:int}/pagar")]
    public async Task<ActionResult<FaturaDto>> Pagar(int id, CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _faturas.PagarAsync(id, academiaId, "Pix (painel)", ct));
    }
}
