namespace Smartemia.Domain.Entidades;

public class Aluno
{
    public int Id { get; set; }

    public int AcademiaId { get; set; }
    public Academia Academia { get; set; } = null!;

    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public DateOnly? DataNascimento { get; set; }

    public Guid QrToken { get; private set; } = Guid.NewGuid();

    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; }

    public List<Assinatura> Assinaturas { get; set; } = new();
    public List<RegistroAcesso> Acessos { get; set; } = new();

    public void RenovarQrToken() => QrToken = Guid.NewGuid();

    public Assinatura? AssinaturaVigente() =>
        Assinaturas
            .Where(a => a.Status != Enums.StatusAssinatura.Cancelada)
            .OrderByDescending(a => a.InicioEm)
            .FirstOrDefault();
}
