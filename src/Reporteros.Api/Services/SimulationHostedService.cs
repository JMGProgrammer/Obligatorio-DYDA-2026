using Microsoft.Extensions.Options;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Options;

namespace Reporteros.Api.Services
{
    public class SimulationHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IOptions<SimulacionOptions> _options;
        private readonly ILogger<SimulationHostedService> _logger;

        public SimulationHostedService(
            IServiceScopeFactory scopeFactory,
            IOptions<SimulacionOptions> options,
            ILogger<SimulationHostedService> logger)
        {
            _scopeFactory = scopeFactory;
            _options = options;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_options.Value.HabilitarBackgroundService)
            {
                _logger.LogInformation("SimulationHostedService deshabilitado por configuración.");
                return;
            }

            // Pequeña espera inicial para permitir que Kestrel y la BD estén listos.
            await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var tickService = scope.ServiceProvider.GetRequiredService<ISimulationTickService>();
                    var resultado = await tickService.ProcesarTickAutomaticoAsync(stoppingToken);

                    if (resultado.PartidosIniciados > 0 ||
                        resultado.PartidosFinalizados > 0 ||
                        resultado.NoticiasGeneradas > 0 ||
                        resultado.FixturesGenerados > 0)
                    {
                        _logger.LogInformation(
                            "Tick simulado ({Fecha}): +{Iniciados} iniciados, +{Finalizados} finalizados, +{Fixtures} fixtures, +{Noticias} noticias.",
                            resultado.FechaSimuladaActual,
                            resultado.PartidosIniciados,
                            resultado.PartidosFinalizados,
                            resultado.FixturesGenerados,
                            resultado.NoticiasGeneradas);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error en el ciclo de simulación automática.");
                }

                var intervalo = Math.Max(5, _options.Value.TickIntervalSeconds);
                await Task.Delay(TimeSpan.FromSeconds(intervalo), stoppingToken);
            }
        }
    }
}
