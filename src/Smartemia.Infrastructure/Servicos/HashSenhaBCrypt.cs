using Smartemia.Application.Comum;

namespace Smartemia.Infrastructure.Servicos;

public class HashSenhaBCrypt : IHashSenha
{
    public string Gerar(string senha) => BCrypt.Net.BCrypt.HashPassword(senha);

    public bool Verificar(string senha, string hash) => BCrypt.Net.BCrypt.Verify(senha, hash);
}
