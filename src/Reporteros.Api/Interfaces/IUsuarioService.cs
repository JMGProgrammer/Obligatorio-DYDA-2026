using Reporteros.Api.DTOs;

namespace Reporteros.Api.Interfaces;

public interface IUsuarioService
{
    Task<LoginResponseDTO?> LoginAsync(LoginRequestDTO dto, CancellationToken ct);
    Task<UsuarioInfoDTO> RegistrarAsync(UsuarioRegistroDTO dto, CancellationToken ct);
    Task<UsuarioInfoDTO?> ObtenerAsync(long id, CancellationToken ct);
    Task<IReadOnlyList<UsuarioInfoDTO>> ListarAsync(CancellationToken ct);
    Task<UsuarioInfoDTO> AdministrarAsync(long id, long actorId, UsuarioActualizarDTO dto, CancellationToken ct);
    Task DesactivarAsync(long id, long actorId, CancellationToken ct);
}
