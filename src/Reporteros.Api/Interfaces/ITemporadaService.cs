using Reporteros.Api.DTOs;
using Reporteros.Api.Models;

namespace Reporteros.Api.Interfaces
{
    public interface ITemporadaService
    {
        Task<IReadOnlyList<TemporadaReadDTO>> ObtenerTodasAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TemporadaReadDTO>> ObtenerPorCompeticionAsync(long competicionId, CancellationToken cancellationToken = default);
        Task<TemporadaReadDTO> CrearAsync(TemporadaCreateDTO dto, CancellationToken cancellationToken = default);
        Task<TemporadaReadDTO?> ObtenerAsync(long id, CancellationToken ct);
        Task<TemporadaReadDTO> ActualizarAsync(long id, TemporadaCreateDTO dto, CancellationToken ct);
        Task EliminarAsync(long id, CancellationToken ct);
        Task<IReadOnlyList<EquipoReadDTO>> ListarEquiposAsync(long id, CancellationToken ct);
        Task InscribirAsync(long id, long equipoId, CancellationToken ct);
        Task RetirarAsync(long id, long equipoId, CancellationToken ct);
    }
}
