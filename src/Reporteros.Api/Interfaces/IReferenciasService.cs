using Reporteros.Api.DTOs;

namespace Reporteros.Api.Interfaces;

public interface IReferenciasService
{
    Task<IReadOnlyList<JuegoDTO>> JuegosAsync(CancellationToken ct);
    Task<IReadOnlyList<FuenteDTO>> FuentesAsync(CancellationToken ct);
    Task<JuegoDTO> GuardarJuegoAsync(long? id, JuegoDTO dto, CancellationToken ct);
    Task<FuenteDTO> GuardarFuenteAsync(long? id, FuenteDTO dto, CancellationToken ct);
    Task EliminarJuegoAsync(long id, CancellationToken ct);
    Task EliminarFuenteAsync(long id, CancellationToken ct);
}
