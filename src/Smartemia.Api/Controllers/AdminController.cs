using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smartemia.Application.Comum;
using Smartemia.Domain.Entidades;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Administrador")]
public class AdminController : ControllerBase
{
    private readonly IProceduresBanco _procedures;
    private readonly Application.Servicos.FaturaService _faturas;

    public AdminController(IProceduresBanco procedures, Application.Servicos.FaturaService faturas)
    {
        _procedures = procedures;
        _faturas = faturas;
    }

    [HttpPost("rotinas-financeiras")]
    public async Task<IActionResult> ExecutarRotinas(CancellationToken ct)
    {
        await _procedures.GerarMensalidadesAsync(ct);
        await _procedures.BloquearInadimplentesAsync(Assinatura.DiasTolerancia, ct);
        var faturasGeradas = await _faturas.GerarFaturasMensaisAsync(ct);
        var suspensas = await _faturas.ProcessarInadimplenciaAsync(ct);

        return Ok(new
        {
            mensagem = "Rotinas financeiras executadas.",
            faturasGeradas,
            academiasSuspensas = suspensas
        });
    }
}
