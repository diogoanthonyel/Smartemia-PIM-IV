using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Smartemia.Application.Dtos;

namespace Smartemia.Api.Autenticacao;

public class GeradorTokenJwt
{
    private readonly IConfiguration _config;

    public GeradorTokenJwt(IConfiguration config) => _config = config;

    public string Gerar(UsuarioLogadoDto usuario)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, usuario.Perfil.ToString())
        };

        if (usuario.AlunoId is not null)
            claims.Add(new Claim("alunoId", usuario.AlunoId.Value.ToString()));

        if (usuario.AcademiaId is not null)
            claims.Add(new Claim("academiaId", usuario.AcademiaId.Value.ToString()));

        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Chave"]!));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Emissor"],
            audience: _config["Jwt:Publico"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(_config.GetValue<int>("Jwt:ExpiraEmHoras", 8)),
            signingCredentials: credenciais);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
