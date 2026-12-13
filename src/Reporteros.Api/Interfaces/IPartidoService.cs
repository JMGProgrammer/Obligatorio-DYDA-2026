using Reporteros.Api.DTOs;
using Reporteros.Api.Models;

namespace Reporteros.Api.Interfaces
{
    public interface IPartidoService
    {
        Task<IReadOnlyList<PartidoReadDTO>> ObtenerPorTemporadaAsync(long temporadaId, CancellationToken cancellationToken = default);
        Task<PagedResult<PartidoReadDTO>> ObtenerPorTemporadaPaginadoAsync(long temporadaId, int page, int pageSize, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<PartidoReadDTO>> ObtenerPorFechaAsync(DateTime fecha, long? deporteId, CancellationToken cancellationToken = default);
        Task<PartidoReadDTO?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken = default);
        Task<PartidoReadDTO> CrearAsync(PartidoCreateDTO dto, CancellationToken cancellationToken = default);
        Task<PartidoReadDTO> ActualizarAsync(long id, PartidoCreateDTO dto, CancellationToken cancellationToken = default);
        Task CancelarAsync(long id, int version, CancellationToken ct);
        Task<IReadOnlyList<PartidoReadDTO>> ObtenerParaMesaAsync(long temporadaId, CancellationToken ct);
        Task<PartidoReadDTO> PublicarResultadoAsync(long id, long editorUsuarioId, PartidoResultadoDTO dto, CancellationToken cancellationToken = default);
    }
}
