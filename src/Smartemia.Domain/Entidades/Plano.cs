namespace Smartemia.Domain.Entidades;

public class Plano
{
    public int Id { get; set; }

    public int AcademiaId { get; set; }
    public Academia Academia { get; set; } = null!;

    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }

    public decimal PrecoMensal { get; set; }

    public int FidelidadeMeses { get; set; } = 1;

    public int? AcessosPorSemana { get; set; }

    public bool PermiteAmigoTreino { get; set; }

    public bool Ativo { get; set; } = true;

    public List<Assinatura> Assinaturas { get; set; } = new();

    public bool PermiteNovaEntrada(int diasTreinadosNaSemana, bool jaTreinouHoje) =>
        AcessosPorSemana is null || jaTreinouHoje || diasTreinadosNaSemana < AcessosPorSemana;
}
