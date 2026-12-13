using Reporteros.Api.DTOs;
using Reporteros.Api.Models;

namespace Reporteros.Api.Interfaces
{
    public interface IFixtureGeneratorService
    {
        Task<int> GenerarFixtureSiFaltaAsync(DateTime ahoraSimulado, CancellationToken ct = default);
        Task<int> GenerarFixtureTemporadaAsync(long temporadaId, DateTime desdeUtc, int cantidadFechas = 2, CancellationToken ct = default);
    }

    public interface INewsGeneratorService
    {
        Task<int> GenerarNoticiasParaTickAsync(
            DateTime ahoraSimulado,
            bool autoPublicar,
            IReadOnlyList<Partido> partidosFinalizadosRecientes,
            CancellationToken ct = default);
    }

    public interface ISimulationTickService
    {
        Task<EstadoSimulacionReadDTO> ObtenerEstadoAsync(CancellationToken ct = default);
        Task<EstadoSimulacionReadDTO> ActualizarConfigAsync(SimulacionConfigUpdateDTO dto, CancellationToken ct = default);
        Task<SimulacionTickResultDTO> AvanzarAsync(TimeSpan delta, CancellationToken ct = default);
        Task<SimulacionTickResultDTO> ProcesarTickAutomaticoAsync(CancellationToken ct = default);
        Task<SimulacionTickResultDTO> ReiniciarAsync(CancellationToken ct = default);
    }
}
