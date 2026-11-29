using Smartemia.Domain.Enums;

namespace Smartemia.Application.Dtos;

public record LoginRequest(string Email, string Senha);

public record AlterarSenhaRequest(string SenhaAtual, string NovaSenha);

public record UsuarioLogadoDto(
    int Id,
    string Nome,
    string Email,
    PerfilUsuario Perfil,
    int? AlunoId,
    int? AcademiaId,
    string? NomeAcademia);

public record RegistroAlunoRequest(
    int AcademiaId,
    string Nome,
    string Cpf,
    string Email,
    string Senha,
    string? Telefone,
    DateOnly? DataNascimento);
