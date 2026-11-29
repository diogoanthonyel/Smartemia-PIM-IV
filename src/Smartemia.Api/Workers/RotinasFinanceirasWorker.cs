using Smartemia.Application.Comum;
using Smartemia.Domain.Entidades;

namespace Smartemia.Api.Workers;

public class RotinasFinanceirasWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly IConfiguration _config;
    private readonly ILogger<RotinasFinanceirasWorker> _logger;

    public RotinasFinanceirasWorker(
        IServiceScopeFactory scopes, IConfiguration config, ILogger<RotinasFinanceirasWorker> logger)
    {
        _scopes = scopes;
        _config = config;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

        var intervalo = TimeSpan.FromHours(_config.GetValue("Rotinas:IntervaloHoras", 6));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var procedures = scope.ServiceProvider.GetRequiredService<IProceduresBanco>();
                var faturas = scope.ServiceProvider
                    .GetRequiredService<Application.Servicos.FaturaService>();

                await procedures.GerarMensalidadesAsync(stoppingToken);
                await procedures.BloquearInadimplentesAsync(Assinatura.DiasTolerancia, stoppingToken);

                await faturas.GerarFaturasMensaisAsync(stoppingToken);
                await faturas.ProcessarInadimplenciaAsync(stoppingToken);

                _logger.LogInformation("Rotinas financeiras executadas com sucesso.");
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Falha ao executar rotinas financeiras; nova tentativa no próximo ciclo.");
            }

            await Task.Delay(intervalo, stoppingToken);
        }
    }
}
