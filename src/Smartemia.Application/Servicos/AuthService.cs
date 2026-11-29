using Microsoft.EntityFrameworkCore;
using Smartemia.Application.Comum;
using Smartemia.Application.Dtos;

namespace Smartemia.Application.Servicos;

public class AuthService
{
    private readonly IApplicationDbContext _db;
    private readonly IHashSenha _hash;

    public AuthService(IApplicationDbContext db, IHashSenha hash)
    {
        _db = db;
        _hash = hash;
    }

    public async Task<UsuarioLogadoDto?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var usuario = await _db.Usuarios
            .Include(u => u.Academia)
            .FirstOrDefaultAsync(u => u.Email == email && u.Ativo, ct);

        if (usuario is null || !_hash.Verificar(request.Senha, usuario.SenhaHash))
            return null;

        if (usuario.Academia is not null && !usuario.Academia.EstaOperacional)
        {
            var gestorDeSuspensa =
                usuario.Perfil == Domain.Enums.PerfilUsuario.Gestor
                && usuario.Academia.Status == Domain.Enums.StatusAcademia.Suspensa;

            if (!gestorDeSuspensa)
            {
                throw new Domain.Excecoes.RegraDeNegocioException(
                    usuario.Academia.Status switch
                    {
                        Domain.Enums.StatusAcademia.Pendente =>
                            "O cadastro da sua academia ainda está em análise pela equipe Smartemia.",
                        Domain.Enums.StatusAcademia.Suspensa =>
                            "O acesso da sua academia está suspenso. O gestor deve regularizar as faturas no painel.",
                        _ => "Sua academia não está ativa na plataforma Smartemia."
                    });
            }
        }

        return new UsuarioLogadoDto(
            usuario.Id, usuario.Nome, usuario.Email, usuario.Perfil,
            usuario.AlunoId, usuario.AcademiaId, usuario.Academia?.Nome);
    }

    public async Task AlterarSenhaAsync(
        int usuarioId, string senhaAtual, string novaSenha, CancellationToken ct = default)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId && u.Ativo, ct)
            ?? throw new Domain.Excecoes.RegraDeNegocioException("Usuário não encontrado.");

        if (!_hash.Verificar(senhaAtual, usuario.SenhaHash))
            throw new Domain.Excecoes.RegraDeNegocioException("Senha atual incorreta.");
        if (novaSenha.Length < 6)
            throw new Domain.Excecoes.RegraDeNegocioException("A nova senha deve ter pelo menos 6 caracteres.");

        usuario.SenhaHash = _hash.Gerar(novaSenha);
        await _db.SaveChangesAsync(ct);
    }
}
