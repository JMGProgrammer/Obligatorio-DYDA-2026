using Microsoft.EntityFrameworkCore;
using Reporteros.Api.Data;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Models;

namespace Reporteros.Api.Services
{
    public class EquipoService : IEquipoService
    {
        private readonly AppDbContext _contexto;
        private readonly IStandingsService _standings;

        public EquipoService(AppDbContext contexto, IStandingsService standings)
        {
            _contexto = contexto;
            _standings = standings;
        }

        public async Task<IReadOnlyList<EquipoReadDTO>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
        {
            return await _contexto.Equipos
                .AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new EquipoReadDTO
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    Slug = e.Slug,
                    Region = e.Region,
                    UrlLogo = e.UrlLogo
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<EquipoPerfilDTO?> ObtenerPerfilAsync(long id, CancellationToken cancellationToken = default)
        {
            var equipo = await _contexto.Equipos
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

            if (equipo is null)
                return null;

            var temporadasParticipadas = await _contexto.EquiposTemporada
                .AsNoTracking()
                .Where(et => et.EquipoId == id)
                .Include(et => et.Temporada).ThenInclude(t => t.Competicion).ThenInclude(c => c.Deporte)
                .Select(et => et.Temporada)
                .OrderByDescending(t => t.Inicio)
                .ToListAsync(cancellationToken);

            var partidos = await _contexto.Partidos
                .AsNoTracking()
                .Where(p => p.EquipoLocalId == id || p.EquipoVisitanteId == id)
                .Include(p => p.Temporada).ThenInclude(t => t.Competicion).ThenInclude(c => c.Deporte)
                .Include(p => p.EquipoLocal)
                .Include(p => p.EquipoVisitante)
                .Include(p => p.Fuente)
                .OrderByDescending(p => p.ProgramadoEn)
                .ToListAsync(cancellationToken);

            var titulos = new List<TituloEquipoDTO>();
            foreach (var temp in temporadasParticipadas.Where(t => string.Equals(t.Estado, "finalizada", StringComparison.OrdinalIgnoreCase)))
            {
                var tabla = await _standings.ObtenerPorTemporadaAsync(temp.Id, cancellationToken);
                if (tabla.Count > 0 && tabla[0].Pts > 0 && tabla[0].EquipoId == id)
                {
                    titulos.Add(new TituloEquipoDTO
                    {
                        CompeticionId = temp.CompeticionId,
                        CompeticionNombre = temp.Competicion.Nombre,
                        TemporadaId = temp.Id,
                        TemporadaEtiqueta = temp.Etiqueta,
                        DeporteNombre = temp.Competicion.Deporte.Nombre,
                        Puntos = tabla[0].Pts
                    });
                }
            }

            return new EquipoPerfilDTO
            {
                Id = equipo.Id,
                Nombre = equipo.Nombre,
                Slug = equipo.Slug,
                Region = equipo.Region,
                UrlLogo = equipo.UrlLogo,
                Titulos = titulos,
                Temporadas = temporadasParticipadas.Select(t => new TemporadaReadDTO
                {
                    Id = t.Id,
                    CompeticionId = t.CompeticionId,
                    CompeticionNombre = t.Competicion.Nombre,
                    Etiqueta = t.Etiqueta,
                    Inicio = t.Inicio,
                    Fin = t.Fin,
                    Estado = t.Estado
                }).ToList(),
                Partidos = partidos.Select(p => PartidoService.Mapear(p)).ToList()
            };
        }

        public Task<EquipoReadDTO> CrearAsync(EquipoCreateDTO dto, CancellationToken cancellationToken = default) => GuardarAsync(new(), dto, cancellationToken);

        public async Task<EquipoReadDTO> ActualizarAsync(long id, EquipoCreateDTO dto, CancellationToken ct)
        {
            var equipo = await _contexto.Equipos.FindAsync([id], ct) ?? throw new KeyNotFoundException("Equipo inexistente.");
            return await GuardarAsync(equipo, dto, ct);
        }

        public async Task EliminarAsync(long id, CancellationToken ct)
        {
            var equipo = await _contexto.Equipos.FindAsync([id], ct) ?? throw new KeyNotFoundException("Equipo inexistente.");
            if (await _contexto.EquiposTemporada.AnyAsync(e => e.EquipoId == id, ct) ||
                await _contexto.Partidos.AnyAsync(p => p.EquipoLocalId == id || p.EquipoVisitanteId == id, ct))
                throw new ConflictoDatosException("El equipo está vinculado a una temporada o a encuentros.");
            _contexto.Equipos.Remove(equipo);
            await _contexto.SaveChangesAsync(ct);
        }

        private async Task<EquipoReadDTO> GuardarAsync(Equipo equipo, EquipoCreateDTO dto, CancellationToken cancellationToken)
        {
            if (await _contexto.Equipos.AnyAsync(e => e.Id != equipo.Id && e.Slug == dto.Slug, cancellationToken))
                throw new ConflictoDatosException("Ya existe un equipo con ese slug.");
            equipo.Nombre = dto.Nombre.Trim();
            equipo.Slug = dto.Slug;
            equipo.Region = dto.Region?.Trim();
            equipo.UrlLogo = dto.UrlLogo?.Trim();

            if (equipo.Id == 0)
                _contexto.Equipos.Add(equipo);
            await _contexto.SaveChangesAsync(cancellationToken);

            return new EquipoReadDTO
            {
                Id = equipo.Id,
                Nombre = equipo.Nombre,
                Slug = equipo.Slug,
                Region = equipo.Region,
                UrlLogo = equipo.UrlLogo
            };
        }
    }
}
