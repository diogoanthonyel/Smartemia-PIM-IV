using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smartemia.Api.Autenticacao;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/mensalidades")]
public class MensalidadesController : ControllerBase
{
    private readonly PagamentoService _pagamentos;

    public MensalidadesController(PagamentoService pagamentos) => _pagamentos = pagamentos;

    [HttpPost("{id:int}/pagar")]
    [Authorize]
    public async Task<ActionResult<MensalidadeDto>> Pagar(
        int id, PagarMensalidadeRequest request, CancellationToken ct)
    {
        var ehEquipeAcademia = User.IsInRole("Gestor") || User.IsInRole("Recepcao");
        var alunoId = ehEquipeAcademia ? null : User.AlunoId();
        var academiaId = ehEquipeAcademia ? User.AcademiaId() : null;

        if (!ehEquipeAcademia && alunoId is null) return Forbid();
        if (ehEquipeAcademia && academiaId is null) return Forbid();

        return Ok(await _pagamentos.PagarAsync(id, alunoId, request.FormaPagamento, academiaId, ct));
    }

    [HttpGet("{id:int}/pix")]
    [Authorize]
    public async Task<ActionResult<PixMensalidadeDto>> Pix(int id, CancellationToken ct)
    {
        var ehEquipeAcademia = User.IsInRole("Gestor") || User.IsInRole("Recepcao");
        var alunoId = ehEquipeAcademia ? null : User.AlunoId();
        var academiaId = ehEquipeAcademia ? User.AcademiaId() : null;

        if (!ehEquipeAcademia && alunoId is null) return Forbid();
        if (ehEquipeAcademia && academiaId is null) return Forbid();

        return Ok(await _pagamentos.GerarPixAsync(id, alunoId, academiaId, ct));
    }
}
