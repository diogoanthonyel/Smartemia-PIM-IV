namespace Smartemia.Domain.Entidades;

public class Catraca
{
    public int Id { get; set; }

    public int AcademiaId { get; set; }
    public Academia Academia { get; set; } = null!;

    public string Codigo { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public string ChaveApi { get; set; } = string.Empty;

    public bool Ativa { get; set; } = true;

    public List<RegistroAcesso> Acessos { get; set; } = new();
}
