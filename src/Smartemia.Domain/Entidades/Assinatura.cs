using Smartemia.Domain.Enums;
using Smartemia.Domain.Excecoes;

namespace Smartemia.Domain.Entidades;

public class Assinatura
{
    public const int DiasTolerancia = 5;

    public int Id { get; set; }
    public int AlunoId { get; set; }
    public Aluno Aluno { get; set; } = null!;
    public int PlanoId { get; set; }
    public Plano Plano { get; set; } = null!;

    public DateTime InicioEm { get; set; }
    public StatusAssinatura Status { get; private set; } = StatusAssinatura.Ativa;
    public DateTime? BloqueadaEm { get; private set; }
    public string? MotivoBloqueio { get; private set; }
    public DateTime? CanceladaEm { get; private set; }

    public List<Mensalidade> Mensalidades { get; set; } = new();

    public void Bloquear(string motivo, DateTime quando)
    {
        if (Status == StatusAssinatura.Cancelada)
            throw new RegraDeNegocioException("Assinatura cancelada não pode ser bloqueada.");

        Status = StatusAssinatura.Bloqueada;
        BloqueadaEm = quando;
        MotivoBloqueio = motivo;
    }

    public void Desbloquear()
    {
        if (Status is not (StatusAssinatura.Bloqueada or StatusAssinatura.AguardandoPagamento)) return;
        Status = StatusAssinatura.Ativa;
        BloqueadaEm = null;
        MotivoBloqueio = null;
    }

    public void AguardarPagamento()
    {
        if (Status == StatusAssinatura.Cancelada)
            throw new RegraDeNegocioException("Assinatura cancelada não pode voltar a aguardar pagamento.");

        Status = StatusAssinatura.AguardandoPagamento;
    }

    public void Cancelar(DateTime quando)
    {
        Status = StatusAssinatura.Cancelada;
        CanceladaEm = quando;

        foreach (var m in Mensalidades.Where(m =>
                     m.Status is StatusMensalidade.Aberta or StatusMensalidade.Vencida))
            m.Cancelar();
    }

    public bool EstaInadimplente(DateTime agora)
    {
        var limite = DateOnly.FromDateTime(agora.AddDays(-DiasTolerancia));
        return Mensalidades.Any(m =>
            m.Status is StatusMensalidade.Aberta or StatusMensalidade.Vencida
            && m.Vencimento < limite);
    }

    public bool TemPendenciaFinanceira() =>
        Mensalidades.Any(m => m.Status is StatusMensalidade.Aberta or StatusMensalidade.Vencida);

    public bool PodeAcessar(DateTime agora) =>
        Status == StatusAssinatura.Ativa && !EstaInadimplente(agora);
}
