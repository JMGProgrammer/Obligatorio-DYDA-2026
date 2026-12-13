using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;

namespace Reporteros.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class SimulacionController : ControllerBase
    {
        private readonly ISimulationTickService _simulationService;
        private readonly IFixtureGeneratorService _fixtureGenerator;

        public SimulacionController(
            ISimulationTickService simulationService,
            IFixtureGeneratorService fixtureGenerator)
        {
            _simulationService = simulationService;
            _fixtureGenerator = fixtureGenerator;
        }

        [HttpGet("estado")]
        [AllowAnonymous]
        public async Task<ActionResult<EstadoSimulacionReadDTO>> GetEstado(CancellationToken ct)
        {
            var estado = await _simulationService.ObtenerEstadoAsync(ct);
            return Ok(estado);
        }

        [HttpPut("config")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<EstadoSimulacionReadDTO>> UpdateConfig(
            [FromBody] SimulacionConfigUpdateDTO dto,
            CancellationToken ct)
        {
            var estado = await _simulationService.ActualizarConfigAsync(dto, ct);
            return Ok(estado);
        }

        [HttpPost("avanzar")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<SimulacionTickResultDTO>> Avanzar(
            [FromBody] SimulacionAvanceDTO dto,
            CancellationToken ct)
        {
            var horas = Math.Clamp(dto.Horas, 0, 24 * 30);
            var dias = Math.Clamp(dto.Dias, 0, 90);
            var delta = TimeSpan.FromDays(dias) + TimeSpan.FromHours(horas);
            if (delta <= TimeSpan.Zero)
                delta = TimeSpan.FromHours(1);

            var resultado = await _simulationService.AvanzarAsync(delta, ct);
            return Ok(resultado);
        }

        [HttpPost("reiniciar")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<SimulacionTickResultDTO>> Reiniciar(CancellationToken ct)
        {
            var resultado = await _simulationService.ReiniciarAsync(ct);
            return Ok(resultado);
        }

        [HttpPost("generar-fixture/{temporadaId:long}")]
        [Authorize(Roles = "admin,editor")]
        public async Task<ActionResult<object>> GenerarFixture(
            long temporadaId,
            [FromQuery] int fechas = 2,
            CancellationToken ct = default)
        {
            var estado = await _simulationService.ObtenerEstadoAsync(ct);
            var creados = await _fixtureGenerator.GenerarFixtureTemporadaAsync(
                temporadaId,
                estado.FechaSimuladaActual,
                Math.Clamp(fechas, 1, 15),
                ct);

            return Ok(new { temporadaId, partidosGenerados = creados });
        }
    }
}
