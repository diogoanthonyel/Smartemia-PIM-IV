namespace Smartemia.Application.Comum;

public interface IDataHora
{
    DateTime Agora { get; }
    DateOnly Hoje { get; }

    DateTime AgoraUtc { get; }
}
