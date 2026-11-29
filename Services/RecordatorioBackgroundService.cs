using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FinanTech.Api.Services;

public class RecordatorioBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    private readonly ILogger<RecordatorioBackgroundService> _logger;

    private static readonly TimeSpan Intervalo =
        TimeSpan.FromMinutes(5);

    public RecordatorioBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<RecordatorioBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Servicio automático de recordatorios iniciado.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope =
                    _scopeFactory.CreateAsyncScope();

                var recordatorioService = scope.ServiceProvider
                    .GetRequiredService<RecordatorioCuotaService>();

                _logger.LogInformation(
                    "Iniciando revisión automática de cuotas.");

                int totalGenerados =
                    await recordatorioService
                        .ProcesarRecordatoriosAsync(stoppingToken);

                _logger.LogInformation(
                    "Revisión finalizada. " +
                    "Recordatorios generados: {Total}",
                    totalGenerados);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error durante la revisión automática de cuotas.");
            }

            try
            {
                await Task.Delay(
                    Intervalo,
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation(
            "Servicio automático de recordatorios detenido.");
    }
}