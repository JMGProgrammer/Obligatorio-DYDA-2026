using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;

namespace Reporteros.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IUsuarioService usuarios) : ControllerBase
{
    [EnableRateLimiting("autenticacion")]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDTO>> Login(LoginRequestDTO dto, CancellationToken ct)
    {
        var sesion = await usuarios.LoginAsync(dto, ct);
        return sesion is null ? Unauthorized(new { error = "Credenciales invalidas." }) : Ok(sesion);
    }

    [EnableRateLimiting("autenticacion")]
    [HttpPost("registro")]
    public async Task<ActionResult<UsuarioInfoDTO>> Registrar(UsuarioRegistroDTO dto, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await usuarios.RegistrarAsync(dto, ct));

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UsuarioInfoDTO>> Me(CancellationToken ct) =>
        Ok(await usuarios.ObtenerAsync(UsuarioActual.ObtenerId(User)!.Value, ct));
}
