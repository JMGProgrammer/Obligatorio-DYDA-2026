using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;

namespace Reporteros.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class EquiposController : ControllerBase
    {
        private readonly IEquipoService _servicio;

        public EquiposController(IEquipoService servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<EquipoReadDTO>>> ObtenerTodos(CancellationToken cancellationToken)
        {
            var resultado = await _servicio.ObtenerTodosAsync(cancellationToken);
            return Ok(resultado);
        }

        [HttpGet("{id:long}/perfil")]
        public async Task<ActionResult<EquipoPerfilDTO>> ObtenerPerfil(long id, CancellationToken cancellationToken)
        {
            var perfil = await _servicio.ObtenerPerfilAsync(id, cancellationToken);
            if (perfil is null)
                return NotFound();
            return Ok(perfil);
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id:long}")]
        public async Task<ActionResult<EquipoReadDTO>> Actualizar(long id, EquipoCreateDTO dto, CancellationToken ct) => Ok(await _servicio.ActualizarAsync(id, dto, ct));

        [Authorize(Roles = "admin")]
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Eliminar(long id, CancellationToken ct)
        {
            await _servicio.EliminarAsync(id, ct);
            return NoContent();
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<ActionResult<EquipoReadDTO>> Crear([FromBody] EquipoCreateDTO dto, CancellationToken cancellationToken)
        {
            var creado = await _servicio.CrearAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(ObtenerTodos), creado);
        }
    }
}
