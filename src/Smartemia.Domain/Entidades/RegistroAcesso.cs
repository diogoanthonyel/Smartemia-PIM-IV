using Smartemia.Domain.Enums;

namespace Smartemia.Domain.Entidades;

public class RegistroAcesso
{
    public long Id { get; set; }

    public int AcademiaId { get; set; }
    public Academia Academia { get; set; } = null!;

    public int? AlunoId { get; set; }
    public Aluno? Aluno { get; set; }

    public int CatracaId { get; set; }
    public Catraca Catraca { get; set; } = null!;

    public DateTime DataHora { get; set; }
    public SentidoAcesso Sentido { get; set; }
    public ResultadoAcesso Resultado { get; set; }

    public string? Motivo { get; set; }
}
