namespace Smartemia.Application.Comum;

public interface IHashSenha
{
    string Gerar(string senha);
    bool Verificar(string senha, string hash);
}
