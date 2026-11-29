using System.Security.Claims;

namespace Smartemia.Api.Autenticacao;

public static class UsuarioAtual
{
    public static int? AlunoId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue("alunoId");
        return int.TryParse(claim, out var id) ? id : null;
    }

    public static int? AcademiaId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue("academiaId");
        return int.TryParse(claim, out var id) ? id : null;
    }
}
