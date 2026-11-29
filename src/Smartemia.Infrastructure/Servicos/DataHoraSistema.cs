using Smartemia.Application.Comum;

namespace Smartemia.Infrastructure.Servicos;

public class DataHoraSistema : IDataHora
{
    public DateTime Agora => DateTime.Now;
    public DateOnly Hoje => DateOnly.FromDateTime(DateTime.Now);
    public DateTime AgoraUtc => DateTime.UtcNow;
}
