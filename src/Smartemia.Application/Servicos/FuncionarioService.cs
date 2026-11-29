using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Application.Dtos;
using Smartemia.Domain.Entidades;
using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Application.Servicos;

public class FuncionarioService
{
    private readonly IApplicationDbContext _db;
    private readonly IHashSenha _hash;
    private readonly IDataHora _dataHora;

    public FuncionarioService(IApplicationDbContext db, IHashSenha hash, IDataHora dataHora)
    {
        _db = db;
        _hash = hash;
        _dataHora = dataHora;
    }

    public async Task<List<FuncionarioDto>> ListarAsync(int academiaId, CancellationToken ct = default) =>
        await _db.Usuarios
            .Where(u => u.AcademiaId == academiaId
                        && (u.Perfil == PerfilUsuario.Gestor || u.Perfil == PerfilUsuario.Recepcao))
            .OrderBy(u => u.Nome)
            .Select(u => new FuncionarioDto(
                u.Id, u.Nome, u.Email, u.Perfil.ToString(), u.Ativo, u.CriadoEm))
            .ToListAsync(ct);

    public async Task<FuncionarioDto> CriarAsync(
        int academiaId, CriarFuncionarioRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (request.Senha.Length < 6)
            throw new RegraDeNegocioException("A senha deve ter pelo menos 6 caracteres.");
        if (await _db.Usuarios.AnyAsync(u => u.Email == email, ct))
            throw new RegraDeNegocioException("Já existe uma conta com este e-mail.");

        var funcionario = new Usuario
        {
            Nome = request.Nome.Trim(),
            Email = email,
            SenhaHash = _hash.Gerar(request.Senha),
            Perfil = PerfilUsuario.Recepcao,
            AcademiaId = academiaId,
            CriadoEm = _dataHora.Agora
        };

        _db.Usuarios.Add(funcionario);
        await _db.SaveChangesAsync(ct);

        return new FuncionarioDto(
            funcionario.Id, funcionario.Nome, funcionario.Email,
            funcionario.Perfil.ToString(), funcionario.Ativo, funcionario.CriadoEm);
    }

    public async Task AlternarAtivoAsync(int academiaId, int usuarioId, CancellationToken ct = default)
    {
        var funcionario = await _db.Usuarios.FirstOrDefaultAsync(
            u => u.Id == usuarioId && u.AcademiaId == academiaId
                 && u.Perfil == PerfilUsuario.Recepcao, ct)
            ?? throw new RegraDeNegocioException("Funcionário não encontrado nesta academia.");

        funcionario.Ativo = !funcionario.Ativo;
        await _db.SaveChangesAsync(ct);
    }
}
