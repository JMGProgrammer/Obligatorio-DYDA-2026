using Reporteros.Api.DTOs;
using Reporteros.Api.Models;

namespace Reporteros.Api.Interfaces
{
    public interface IEquipoService
    {
        Task<IReadOnlyList<EquipoReadDTO>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
        Task<EquipoPerfilDTO?> ObtenerPerfilAsync(long id, CancellationToken cancellationToken = default);
        Task<EquipoReadDTO> CrearAsync(EquipoCreateDTO dto, CancellationToken cancellationToken = default);
        Task<EquipoReadDTO> ActualizarAsync(long id, EquipoCreateDTO dto, CancellationToken ct);
        Task EliminarAsync(long id, CancellationToken ct);
    }
}
