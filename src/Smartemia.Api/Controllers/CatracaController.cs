using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/catraca")]
public class CatracaController : ControllerBase
{
    public const string CabecalhoChave = "X-Catraca-Key";

    private readonly AcessoService _acessos;
    private readonly IApplicationDbContext _db;

    public CatracaController(AcessoService acessos, IApplicationDbContext db)
    {
        _acessos = acessos;
        _db = db;
    }

    [HttpPost("passagem")]
    public async Task<ActionResult<PassagemResponse>> Passagem(PassagemRequest request, CancellationToken ct)
    {
        if (!Request.Headers.TryGetValue(CabecalhoChave, out var chave))
            return Unauthorized(new { erro = $"Cabeçalho {CabecalhoChave} ausente." });

        var catraca = await _db.Catracas
            .FirstOrDefaultAsync(c => c.ChaveApi == chave.ToString() && c.Ativa, ct);

        if (catraca is null)
            return Unauthorized(new { erro = "Catraca não autorizada." });

        var resposta = await _acessos.RegistrarPassagemAsync(
            catraca.Id, catraca.AcademiaId, request, ct);
        return Ok(resposta);
    }
}
