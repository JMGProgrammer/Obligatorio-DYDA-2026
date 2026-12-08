using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;

namespace Reporteros.Api.Controllers;

[ApiController]
[Route("api/v1/admin/usuarios")]
[Authorize(Roles = "admin")]
public sealed class UsuariosController(IUsuarioService usuarios) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UsuarioInfoDTO>>> Obtener(CancellationToken ct) => Ok(await usuarios.ListarAsync(ct));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<UsuarioInfoDTO>> Obtener(long id, CancellationToken ct)
    {
        var usuario = await usuarios.ObtenerAsync(id, ct);
        return usuario is null ? NotFound() : Ok(usuario);
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioInfoDTO>> Crear(UsuarioRegistroDTO dto, CancellationToken ct)
    {
        var usuario = await usuarios.RegistrarAsync(dto, ct);
        return CreatedAtAction(nameof(Obtener), new { id = usuario.Id }, usuario);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<UsuarioInfoDTO>> Actualizar(long id, UsuarioActualizarDTO dto, CancellationToken ct) =>
        Ok(await usuarios.AdministrarAsync(id, UsuarioActual.ObtenerId(User)!.Value, dto, ct));

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Desactivar(long id, CancellationToken ct)
    {
        await usuarios.DesactivarAsync(id, UsuarioActual.ObtenerId(User)!.Value, ct);
        return NoContent();
    }
}
