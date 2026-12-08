using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;

namespace Reporteros.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CompeticionesController : ControllerBase
    {
        private readonly ICompeticionService _servicio;

        public CompeticionesController(ICompeticionService servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CompeticionReadDTO>>> ObtenerTodas(CancellationToken cancellationToken)
        {
            var resultado = await _servicio.ObtenerTodasAsync(cancellationToken);
            return Ok(resultado);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<CompeticionReadDTO>> ObtenerPorId(long id, CancellationToken cancellationToken)
        {
            var resultado = await _servicio.ObtenerPorIdAsync(id, cancellationToken);
            if (resultado is null)
                return NotFound();
            return Ok(resultado);
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id:long}")]
        public async Task<ActionResult<CompeticionReadDTO>> Actualizar(long id, CompeticionCreateDTO dto, CancellationToken ct) => Ok(await _servicio.ActualizarAsync(id, dto, ct));

        [Authorize(Roles = "admin")]
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Eliminar(long id, CancellationToken ct)
        {
            await _servicio.EliminarAsync(id, ct);
            return NoContent();
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<ActionResult<CompeticionReadDTO>> Crear([FromBody] CompeticionCreateDTO dto, CancellationToken cancellationToken)
        {
            try
            {
                var creado = await _servicio.CrearAsync(dto, cancellationToken);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
