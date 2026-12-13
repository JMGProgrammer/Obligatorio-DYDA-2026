using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reporteros.Api.Data;
using Reporteros.Api.DTOs;
using Reporteros.Api.Models;

namespace Reporteros.Api.Controllers;

/// <summary>
/// Endpoints de la sección Esports. Expone competiciones, ediciones, equipos,
/// partidos y clasificaciones filtradas por el deporte "esports" (DeporteId=3),
/// con metadatos de procedencia (fuente, estado fuente, estado editorial).
/// </summary>
[ApiController]
[Route("api/esports")]
public class EsportsController(AppDbContext contexto) : ControllerBase
{
    [HttpGet("competitions")]
    public async Task<ActionResult<IReadOnlyList<EsportCompetitionDto>>> Competiciones(CancellationToken ct)
    {
        var resultado = await contexto.Competiciones
            .AsNoTracking()
            .Where(c => c.Deporte.Slug == "esports")
            .Include(c => c.Juego)
            .OrderBy(c => c.Nombre)
            .Select(c => new EsportCompetitionDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                JuegoNombre = c.Juego != null ? c.Juego.Nombre : string.Empty,
                Formato = c.Formato,
                UrlLogo = c.UrlLogo,
                SourceUrl = c.SourceUrl,
                SourceStatus = c.SourceStatus,
                EditorialStatus = c.EditorialStatus,
                LastVerifiedAt = c.LastVerifiedAt
            })
            .ToListAsync(ct);
        return Ok(resultado);
    }

    [HttpGet("competitions/{id:long}/editions")]
    public async Task<ActionResult<IReadOnlyList<EsportEditionDto>>> Ediciones(long id, CancellationToken ct)
    {
        var existe = await contexto.Competiciones
            .AsNoTracking()
            .AnyAsync(c => c.Id == id && c.Deporte.Slug == "esports", ct);
        if (!existe)
            return NotFound();

        var resultado = await contexto.Temporadas
            .AsNoTracking()
            .Where(t => t.CompeticionId == id)
            .OrderBy(t => t.Inicio)
            .Select(t => new EsportEditionDto
            {
                Id = t.Id,
                CompeticionId = t.CompeticionId,
                Etiqueta = t.Etiqueta,
                SeasonCode = t.SeasonCode,
                Inicio = t.Inicio,
                Fin = t.Fin,
                Estado = t.Estado,
                SourceStatus = t.SourceStatus,
                EditorialStatus = t.EditorialStatus,
                SourceUrl = t.SourceUrl,
                LastVerifiedAt = t.LastVerifiedAt
            })
            .ToListAsync(ct);
        return Ok(resultado);
    }

    [HttpGet("editions/{id:long}/teams")]
    public async Task<ActionResult<IReadOnlyList<EsportTeamDto>>> Equipos(long id, CancellationToken ct)
    {
        var existe = await contexto.Temporadas
            .AsNoTracking()
            .Include(t => t.Competicion)
            .AnyAsync(t => t.Id == id && t.Competicion.Deporte.Slug == "esports", ct);
        if (!existe)
            return NotFound();

        var resultado = await contexto.EquiposTemporada
            .AsNoTracking()
            .Include(et => et.Equipo)
            .Where(et => et.TemporadaId == id)
            .OrderBy(et => et.Equipo.Nombre)
            .Select(et => new EsportTeamDto
            {
                Id = et.Equipo.Id,
                Nombre = et.Equipo.Nombre,
                Slug = et.Equipo.Slug,
                Region = et.Equipo.Region,
                UrlLogo = et.Equipo.UrlLogo
            })
            .ToListAsync(ct);
        return Ok(resultado);
    }

    [HttpGet("editions/{id:long}/matches")]
    public async Task<ActionResult<IReadOnlyList<EsportMatchDto>>> Partidos(long id, CancellationToken ct)
    {
        var existe = await contexto.Temporadas
            .AsNoTracking()
            .Include(t => t.Competicion)
            .AnyAsync(t => t.Id == id && t.Competicion.Deporte.Slug == "esports", ct);
        if (!existe)
            return NotFound();

        var resultado = await contexto.Partidos
            .AsNoTracking()
            .Include(p => p.EquipoLocal)
            .Include(p => p.EquipoVisitante)
            .Where(p => p.TemporadaId == id)
            .OrderBy(p => p.ProgramadoEn)
            .Select(p => new EsportMatchDto
            {
                Id = p.Id,
                TemporadaId = p.TemporadaId,
                EquipoLocalId = p.EquipoLocalId,
                EquipoLocalNombre = p.EquipoLocal.Nombre,
                EquipoVisitanteId = p.EquipoVisitanteId,
                EquipoVisitanteNombre = p.EquipoVisitante.Nombre,
                ProgramadoEn = p.ProgramadoEn,
                Estado = p.Estado,
                PuntosLocal = p.PuntosLocal,
                PuntosVisitante = p.PuntosVisitante,
                MejorDe = p.MejorDe
            })
            .ToListAsync(ct);
        return Ok(resultado);
    }

    [HttpGet("editions/{id:long}/standings")]
    public async Task<ActionResult<IReadOnlyList<EsportStandingDto>>> Clasificacion(long id, CancellationToken ct)
    {
        var existe = await contexto.Temporadas
            .AsNoTracking()
            .Include(t => t.Competicion)
            .AnyAsync(t => t.Id == id && t.Competicion.Deporte.Slug == "esports", ct);
        if (!existe)
            return NotFound();

        // Clasificación simple basada en partidos finalizados: victoria=3, empate=1, derrota=0.
        var partidos = await contexto.Partidos
            .AsNoTracking()
            .Where(p => p.TemporadaId == id && p.Estado == "finalizado")
            .ToListAsync(ct);

        var tabla = new Dictionary<long, (string Nombre, int J, int G, int E, int P, int Pts)>();

        foreach (var p in partidos)
        {
            if (!tabla.ContainsKey(p.EquipoLocalId))
                tabla[p.EquipoLocalId] = (p.EquipoLocal.Nombre, 0, 0, 0, 0, 0);
            if (!tabla.ContainsKey(p.EquipoVisitanteId))
                tabla[p.EquipoVisitanteId] = (p.EquipoVisitante.Nombre, 0, 0, 0, 0, 0);

            var local = tabla[p.EquipoLocalId];
            var visitante = tabla[p.EquipoVisitanteId];
            local.J++; visitante.J++;

            if (p.PuntosLocal > p.PuntosVisitante)
            {
                local.G++; local.Pts += 3;
                visitante.P++;
            }
            else if (p.PuntosLocal < p.PuntosVisitante)
            {
                visitante.G++; visitante.Pts += 3;
                local.P++;
            }
            else
            {
                local.E++; local.Pts += 1;
                visitante.E++; visitante.Pts += 1;
            }

            tabla[p.EquipoLocalId] = local;
            tabla[p.EquipoVisitanteId] = visitante;
        }

        var resultado = tabla
            .Select((kv, i) => new EsportStandingDto
            {
                Posicion = i + 1,
                EquipoId = kv.Key,
                EquipoNombre = kv.Value.Nombre,
                Jugados = kv.Value.J,
                Ganados = kv.Value.G,
                Empatados = kv.Value.E,
                Perdidos = kv.Value.P,
                Puntos = kv.Value.Pts
            })
            .OrderByDescending(s => s.Puntos)
            .ThenByDescending(s => s.Ganados)
            .ThenBy(s => s.EquipoNombre)
            .ToList();

        return Ok(resultado);
    }

    [HttpGet("teams")]
    public async Task<ActionResult<IReadOnlyList<EsportTeamDto>>> Equipos(CancellationToken ct)
    {
        var resultado = await contexto.EquiposTemporada
            .AsNoTracking()
            .Include(et => et.Equipo)
            .ThenInclude(e => e!)
            .Where(et => et.Temporada.Competicion.Deporte.Slug == "esports")
            .Select(et => et.Equipo)
            .Distinct()
            .OrderBy(e => e.Nombre)
            .Select(e => new EsportTeamDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Slug = e.Slug,
                Region = e.Region,
                UrlLogo = e.UrlLogo
            })
            .ToListAsync(ct);
        return Ok(resultado);
    }

    [HttpGet("games")]
    public async Task<ActionResult<IReadOnlyList<object>>> Juegos(CancellationToken ct)
    {
        var resultado = await contexto.Juegos
            .AsNoTracking()
            .Where(j => j.Deporte.Slug == "esports")
            .OrderBy(j => j.Nombre)
            .Select(j => new
            {
                Id = j.Id,
                Nombre = j.Nombre,
                Slug = j.Slug
            })
            .ToListAsync(ct);
        return Ok(resultado);
    }
}
