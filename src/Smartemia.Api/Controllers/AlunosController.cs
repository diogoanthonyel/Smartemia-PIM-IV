using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smartemia.Api.Autenticacao;
using Smartemia.Application.Dtos;
using Smartemia.Application.Servicos;

namespace Smartemia.Api.Controllers;

[ApiController]
[Route("api/alunos")]
public class AlunosController : ControllerBase
{
    private readonly AlunoService _alunos;

    public AlunosController(AlunoService alunos) => _alunos = alunos;

    [HttpGet("meu-perfil")]
    [Authorize(Roles = "Aluno")]
    public async Task<ActionResult<MeuPerfilDto>> MeuPerfil(CancellationToken ct)
    {
        var alunoId = User.AlunoId();
        if (alunoId is null) return Forbid();

        var perfil = await _alunos.MeuPerfilAsync(alunoId.Value, ct);
        return perfil is null ? NotFound() : Ok(perfil);
    }

    [HttpGet("meus-acessos")]
    [Authorize(Roles = "Aluno")]
    public async Task<ActionResult<List<MeuAcessoDto>>> MeusAcessos(CancellationToken ct)
    {
        var alunoId = User.AlunoId();
        if (alunoId is null) return Forbid();

        return Ok(await _alunos.MeusAcessosAsync(alunoId.Value, 20, ct));
    }

    [HttpPost("renovar-qr")]
    [Authorize(Roles = "Aluno")]
    public async Task<IActionResult> RenovarQr(CancellationToken ct)
    {
        var alunoId = User.AlunoId();
        if (alunoId is null) return Forbid();

        var novoToken = await _alunos.RenovarQrTokenAsync(alunoId.Value, ct);
        return Ok(new { qrToken = novoToken });
    }

    [HttpGet("minha-frequencia")]
    [Authorize(Roles = "Aluno")]
    public async Task<ActionResult<List<DateOnly>>> MinhaFrequencia(CancellationToken ct)
    {
        var alunoId = User.AlunoId();
        if (alunoId is null) return Forbid();

        return Ok(await _alunos.MinhaFrequenciaAsync(alunoId.Value, ct));
    }

    [HttpGet]
    [Authorize(Roles = "Gestor,Recepcao")]
    public async Task<ActionResult<List<AlunoDto>>> Listar(CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        return Ok(await _alunos.ListarAsync(academiaId.Value, ct));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Gestor,Recepcao")]
    public async Task<ActionResult<MeuPerfilDto>> Detalhe(int id, CancellationToken ct)
    {
        var academiaId = User.AcademiaId();
        if (academiaId is null) return Forbid();

        var perfil = await _alunos.MeuPerfilAsync(id, ct);
        if (perfil is null) return NotFound();

        var pertence = await _alunos.PerteceAAcademiaAsync(id, academiaId.Value, ct);
        return pertence ? Ok(perfil) : NotFound();
    }
}
