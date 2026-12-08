using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;

namespace Reporteros.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TemporadasController : ControllerBase
    {
        private readonly ITemporadaService _servicio;

        public TemporadasController(ITemporadaService servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TemporadaReadDTO>>> ObtenerTodas(CancellationToken cancellationToken)
        {
            var resultado = await _servicio.ObtenerTodasAsync(cancellationToken);
            return Ok(resultado);
        }

        [HttpGet("por-competicion/{competicionId:long}")]
        public async Task<ActionResult<IReadOnlyList<TemporadaReadDTO>>> ObtenerPorCompeticion(long competicionId, CancellationToken cancellationToken)
        {
            var resultado = await _servicio.ObtenerPorCompeticionAsync(competicionId, cancellationToken);
            return Ok(resultado);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<TemporadaReadDTO>> Obtener(long id, CancellationToken ct)
        {
            var temporada = await _servicio.ObtenerAsync(id, ct);
            return temporada is null ? NotFound() : Ok(temporada);
        }

        [HttpGet("{id:long}/equipos")]
        public async Task<ActionResult<IReadOnlyList<EquipoReadDTO>>> Equipos(long id, CancellationToken ct) => Ok(await _servicio.ListarEquiposAsync(id, ct));

        [Authorize(Roles = "admin")]
        [HttpPut("{id:long}/equipos/{equipoId:long}")]
        public async Task<IActionResult> Inscribir(long id, long equipoId, CancellationToken ct)
        {
            await _servicio.InscribirAsync(id, equipoId, ct);
            return NoContent();
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id:long}/equipos/{equipoId:long}")]
        public async Task<IActionResult> Retirar(long id, long equipoId, CancellationToken ct)
        {
            await _servicio.RetirarAsync(id, equipoId, ct);
            return NoContent();
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id:long}")]
        public async Task<ActionResult<TemporadaReadDTO>> Actualizar(long id, TemporadaCreateDTO dto, CancellationToken ct) => Ok(await _servicio.ActualizarAsync(id, dto, ct));

        [Authorize(Roles = "admin")]
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Eliminar(long id, CancellationToken ct)
        {
            await _servicio.EliminarAsync(id, ct);
            return NoContent();
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<ActionResult<TemporadaReadDTO>> Crear([FromBody] TemporadaCreateDTO dto, CancellationToken cancellationToken)
        {
            try
            {
                var creado = await _servicio.CrearAsync(dto, cancellationToken);
                return CreatedAtAction(nameof(ObtenerPorCompeticion), new { competicionId = creado.CompeticionId }, creado);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
