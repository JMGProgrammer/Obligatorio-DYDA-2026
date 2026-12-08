using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;

namespace Reporteros.Api.Controllers;

[ApiController]
[Route("api/v1/articulos")]
public sealed class ArticulosController(IArticuloService servicio) : ControllerBase
{
    private long ActorId => UsuarioActual.ObtenerId(User)!.Value;
    private string Rol => User.FindFirstValue(ClaimTypes.Role)!;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ArticuloReadDTO>>> ObtenerPublicados(CancellationToken ct) => Ok(await servicio.ObtenerPublicadosAsync(ct));

    [HttpGet("{slug}")]
    public async Task<ActionResult<ArticuloReadDTO>> ObtenerPorSlug(string slug, CancellationToken ct)
    {
        var articulo = await servicio.ObtenerPorSlugAsync(slug, ct);
        return articulo is null ? NotFound() : Ok(articulo);
    }

    [Authorize(Roles = "admin,editor,revisor")]
    [HttpGet("/api/v1/admin/articulos")]
    public async Task<ActionResult<IReadOnlyList<ArticuloReadDTO>>> ObtenerMesa(CancellationToken ct) => Ok(await servicio.ObtenerMesaAsync(ActorId, Rol, ct));

    [Authorize(Roles = "admin,editor")]
    [HttpPost("/api/v1/admin/articulos")]
    public async Task<ActionResult<ArticuloReadDTO>> CrearBorrador(ArticuloCreateDTO dto, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await servicio.CrearBorradorAsync(dto, ActorId, ct));

    [Authorize(Roles = "admin,editor")]
    [HttpPut("/api/v1/admin/articulos/{id:long}")]
    public async Task<ActionResult<ArticuloReadDTO>> Editar(long id, ArticuloEditarDTO dto, CancellationToken ct) =>
        Ok(await servicio.EditarAsync(id, ActorId, Rol, dto, ct));

    [Authorize(Roles = "admin,editor")]
    [HttpPost("/api/v1/admin/articulos/{id:long}/revision")]
    public async Task<ActionResult<ArticuloReadDTO>> Enviar(long id, [FromQuery] int version, CancellationToken ct) =>
        Ok(await servicio.EnviarAsync(id, ActorId, Rol, version, ct));

    [Authorize(Roles = "admin,revisor")]
    [HttpPut("/api/v1/admin/articulos/{id:long}/revision")]
    public async Task<ActionResult<ArticuloReadDTO>> Revisar(long id, ArticuloDecisionDTO dto, CancellationToken ct) =>
        Ok(await servicio.RevisarAsync(id, ActorId, Rol, dto, ct));

    [Authorize(Roles = "admin,revisor")]
    [HttpPost("/api/v1/admin/articulos/{id:long}/publish")]
    public async Task<ActionResult<ArticuloReadDTO>> Publicar(long id, [FromQuery] int? version, CancellationToken ct) =>
        Ok(await servicio.PublicarAsync(id, ActorId, Rol, version, ct));

    [Authorize(Roles = "admin,editor,revisor")]
    [HttpDelete("/api/v1/admin/articulos/{id:long}")]
    public async Task<IActionResult> Archivar(long id, [FromQuery] int version, CancellationToken ct)
    {
        await servicio.ArchivarAsync(id, ActorId, Rol, version, ct);
        return NoContent();
    }
}
