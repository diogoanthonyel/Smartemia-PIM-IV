namespace Smartemia.Application.Comum;

public interface IProceduresBanco
{
    Task<int> GerarMensalidadesAsync(CancellationToken ct = default);

    Task<int> BloquearInadimplentesAsync(int diasTolerancia, CancellationToken ct = default);
}
