using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smartemia.Api.Autenticacao;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "Gestor,Recepcao")]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _dashboard;

    public DashboardController(DashboardService dashboard) => _dashboard = dashboard;

    [HttpGet("presentes")]
    public async Task<ActionResult<List<PresenteDto>>> Presentes(CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _dashboard.PresentesAgoraAsync(academiaId.Value, ct));
    }

    [HttpGet("fluxo-dia")]
    public async Task<ActionResult<FluxoDiaDto>> FluxoDia(
        [FromQuery] DateOnly? data, CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _dashboard.FluxoDoDiaAsync(academiaId.Value, data, ct));
    }

    [HttpGet("estatisticas")]
    [Authorize(Roles = "Gestor")]
    public async Task<ActionResult<EstatisticasAcademiaDto>> Estatisticas(
        [FromQuery] int dias = 30, CancellationToken ct = default)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _dashboard.EstatisticasAsync(academiaId.Value, dias, ct));
    }

    [HttpGet("faturamento")]
    [Authorize(Roles = "Gestor")]
    public async Task<ActionResult<FaturamentoDto>> Faturamento(
        [FromQuery] int meses = 12, CancellationToken ct = default)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _dashboard.FaturamentoAsync(academiaId.Value, meses, ct));
    }

    [HttpGet("historico")]
    public async Task<ActionResult<List<RegistroAcessoDto>>> Historico(
        [FromQuery] DateOnly? de, [FromQuery] DateOnly? ate,
        [FromQuery] string? aluno, [FromQuery] bool apenasNegados = false,
        [FromQuery] int limite = 200, CancellationToken ct = default)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _dashboard.HistoricoAsync(
            academiaId.Value, de, ate, aluno, apenasNegados, limite, ct));
    }
}
