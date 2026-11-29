namespace Smartemia.Domain.Entidades;

public class CodigoUsado
{
    public long Id { get; set; }
    public int AlunoId { get; set; }
    public Aluno Aluno { get; set; } = null!;

    public long Janela { get; set; }

    public bool ComAmigo { get; set; }

    public DateTime UsadoEm { get; set; }
}
