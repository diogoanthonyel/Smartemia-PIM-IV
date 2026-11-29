using Smartemia.Domain.Enums;

namespace Smartemia.Domain.Entidades;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public PerfilUsuario Perfil { get; set; }

    public int? AlunoId { get; set; }
    public Aluno? Aluno { get; set; }

    public int? AcademiaId { get; set; }
    public Academia? Academia { get; set; }

    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; }
}
