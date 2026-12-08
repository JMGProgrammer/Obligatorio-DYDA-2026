using Reporteros.Api.DTOs;

namespace Reporteros.Api.Interfaces
{
    public interface IArticuloService
    {
        Task<IReadOnlyList<ArticuloReadDTO>> ObtenerPublicadosAsync(CancellationToken cancellationToken = default);
        Task<ArticuloReadDTO?> ObtenerPorSlugAsync(string slug, CancellationToken cancellationToken = default);
        Task<ArticuloReadDTO> CrearBorradorAsync(ArticuloCreateDTO dto, long autorUsuarioId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ArticuloReadDTO>> ObtenerMesaAsync(long actorId, string rol, CancellationToken ct);
        Task<ArticuloReadDTO> EditarAsync(long id, long actorId, string rol, ArticuloEditarDTO dto, CancellationToken ct);
        Task<ArticuloReadDTO> EnviarAsync(long id, long actorId, string rol, int version, CancellationToken ct);
        Task<ArticuloReadDTO> RevisarAsync(long id, long actorId, string rol, ArticuloDecisionDTO dto, CancellationToken ct);
        Task<ArticuloReadDTO> PublicarAsync(long id, long actorId, string rol, int? version, CancellationToken ct);
        Task ArchivarAsync(long id, long actorId, string rol, int version, CancellationToken ct);
    }
}
