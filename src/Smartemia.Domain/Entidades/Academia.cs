using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Domain.Entidades;

public class Academia
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string? Cep { get; set; }
    public string? Logradouro { get; set; }
    public string? Bairro { get; set; }
    public string Cidade { get; set; } = string.Empty;
    public string Uf { get; set; } = string.Empty;
    public string EmailContato { get; set; } = string.Empty;
    public string? Telefone { get; set; }

    public decimal MensalidadePlataforma { get; set; } = 299.90m;

    public StatusAcademia Status { get; private set; } = StatusAcademia.Pendente;
    public DateTime CriadaEm { get; set; }
    public DateTime? AprovadaEm { get; private set; }
    public string? MotivoRejeicao { get; private set; }

    public List<FaturaPlataforma> Faturas { get; set; } = new();
    public List<Aluno> Alunos { get; set; } = new();
    public List<Plano> Planos { get; set; } = new();
    public List<Catraca> Catracas { get; set; } = new();
    public List<Usuario> Usuarios { get; set; } = new();

    public bool EstaOperacional => Status == StatusAcademia.Aprovada;

    public void Aprovar(DateTime quando)
    {
        if (Status == StatusAcademia.Aprovada)
            throw new RegraDeNegocioException("Esta academia já está aprovada.");

        Status = StatusAcademia.Aprovada;
        AprovadaEm = quando;
        MotivoRejeicao = null;
    }

    public void Rejeitar(string motivo)
    {
        if (Status == StatusAcademia.Aprovada)
            throw new RegraDeNegocioException(
                "Academia aprovada não pode ser rejeitada; suspenda-a se necessário.");

        Status = StatusAcademia.Rejeitada;
        MotivoRejeicao = motivo;
    }

    public void Suspender(string motivo)
    {
        Status = StatusAcademia.Suspensa;
        MotivoRejeicao = motivo;
    }

    public void Reativar()
    {
        if (Status != StatusAcademia.Suspensa)
            throw new RegraDeNegocioException("Apenas academias suspensas podem ser reativadas.");

        Status = StatusAcademia.Aprovada;
    }
}
