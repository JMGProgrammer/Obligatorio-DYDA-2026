using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;

namespace Reporteros.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PartidosController : ControllerBase
    {
        private readonly IPartidoService _servicio;

        public PartidosController(IPartidoService servicio)
        {
            _servicio = servicio;
        }

        [HttpGet("por-temporada/{temporadaId:long}")]
        public async Task<ActionResult<object>> ObtenerPorTemporada(
            long temporadaId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] bool paginado = false,
            CancellationToken cancellationToken = default)
        {
            if (paginado)
            {
                var resultado = await _servicio.ObtenerPorTemporadaPaginadoAsync(temporadaId, page, pageSize, cancellationToken);
                return Ok(resultado);
            }

            var lista = await _servicio.ObtenerPorTemporadaAsync(temporadaId, cancellationToken);
            return Ok(lista);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<PartidoReadDTO>>> ObtenerPorFecha([FromQuery] DateTime fecha, [FromQuery] long? deporteId, CancellationToken cancellationToken)
        {
            var resultado = await _servicio.ObtenerPorFechaAsync(fecha, deporteId, cancellationToken);
            return Ok(resultado);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<PartidoReadDTO>> ObtenerPorId(long id, CancellationToken cancellationToken)
        {
            var partido = await _servicio.ObtenerPorIdAsync(id, cancellationToken);
            if (partido is null) return NotFound();
            return Ok(partido);
        }

        [Authorize(Roles = "admin,editor")]
        [HttpPost]
        public async Task<ActionResult<PartidoReadDTO>> Crear([FromBody] PartidoCreateDTO dto, CancellationToken cancellationToken)
        {
            try
            {
                var creado = await _servicio.CrearAsync(dto, cancellationToken);
                return CreatedAtAction(nameof(ObtenerPorTemporada), new { temporadaId = creado.TemporadaId }, creado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id:long}")]
        public async Task<ActionResult<PartidoReadDTO>> Actualizar(long id, PartidoCreateDTO dto, CancellationToken cancellationToken)
        {
            return Ok(await _servicio.ActualizarAsync(id, dto, cancellationToken));
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Cancelar(long id, [FromQuery] int version, CancellationToken ct)
        {
            await _servicio.CancelarAsync(id, version, ct);
            return NoContent();
        }

        [Authorize(Roles = "admin,editor,revisor")]
        [HttpGet("/api/v1/admin/partidos/por-temporada/{temporadaId:long}")]
        public async Task<ActionResult<IReadOnlyList<PartidoReadDTO>>> ObtenerParaMesa(long temporadaId, CancellationToken ct) =>
            Ok(await _servicio.ObtenerParaMesaAsync(temporadaId, ct));

        [Authorize(Roles = "admin,editor,revisor")]
        [HttpPut("{id:long}/resultado")]
        public async Task<ActionResult<PartidoReadDTO>> PublicarResultado(long id, [FromBody] PartidoResultadoDTO dto, CancellationToken cancellationToken)
        {
            var editorId = UsuarioActual.ObtenerId(User);
            if (editorId is null)
                return Unauthorized(new { error = "Sesión no válida." });

            try
            {
                var resultado = await _servicio.PublicarResultadoAsync(id, editorId.Value, dto, cancellationToken);
                return Ok(resultado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }
    }
}
