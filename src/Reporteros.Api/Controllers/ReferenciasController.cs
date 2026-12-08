using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;

namespace Reporteros.Api.Controllers;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "admin,editor,revisor")]
public sealed class ReferenciasController(IReferenciasService referencias) : ControllerBase
{
    [HttpGet("juegos")]
    public async Task<ActionResult<IReadOnlyList<JuegoDTO>>> Juegos(CancellationToken ct) => Ok(await referencias.JuegosAsync(ct));

    [HttpGet("fuentes")]
    public async Task<ActionResult<IReadOnlyList<FuenteDTO>>> Fuentes(CancellationToken ct) => Ok(await referencias.FuentesAsync(ct));

    [Authorize(Roles = "admin")]
    [HttpPost("juegos")]
    public async Task<ActionResult<JuegoDTO>> CrearJuego(JuegoDTO dto, CancellationToken ct) => StatusCode(201, await referencias.GuardarJuegoAsync(null, dto, ct));

    [Authorize(Roles = "admin")]
    [HttpPut("juegos/{id:long}")]
    public async Task<ActionResult<JuegoDTO>> ActualizarJuego(long id, JuegoDTO dto, CancellationToken ct) => Ok(await referencias.GuardarJuegoAsync(id, dto, ct));

    [Authorize(Roles = "admin")]
    [HttpDelete("juegos/{id:long}")]
    public async Task<IActionResult> EliminarJuego(long id, CancellationToken ct)
    {
        await referencias.EliminarJuegoAsync(id, ct);
        return NoContent();
    }

    [Authorize(Roles = "admin")]
    [HttpPost("fuentes")]
    public async Task<ActionResult<FuenteDTO>> CrearFuente(FuenteDTO dto, CancellationToken ct) => StatusCode(201, await referencias.GuardarFuenteAsync(null, dto, ct));

    [Authorize(Roles = "admin")]
    [HttpPut("fuentes/{id:long}")]
    public async Task<ActionResult<FuenteDTO>> ActualizarFuente(long id, FuenteDTO dto, CancellationToken ct) => Ok(await referencias.GuardarFuenteAsync(id, dto, ct));

    [Authorize(Roles = "admin")]
    [HttpDelete("fuentes/{id:long}")]
    public async Task<IActionResult> EliminarFuente(long id, CancellationToken ct)
    {
        await referencias.EliminarFuenteAsync(id, ct);
        return NoContent();
    }
}
