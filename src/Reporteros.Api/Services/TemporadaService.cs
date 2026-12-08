using Microsoft.EntityFrameworkCore;
using Reporteros.Api.Data;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Models;

namespace Reporteros.Api.Services;

public class TemporadaService(AppDbContext db) : ITemporadaService
{
    private static IQueryable<TemporadaReadDTO> Proyectar(IQueryable<Temporada> temporadas) => temporadas.Select(t => new TemporadaReadDTO
    {
        Id = t.Id,
        CompeticionId = t.CompeticionId,
        CompeticionNombre = t.Competicion.Nombre,
        Etiqueta = t.Etiqueta,
        Inicio = t.Inicio,
        Fin = t.Fin,
        Estado = t.Estado,
        ReglasJson = t.ReglasJson
    });

    public async Task<IReadOnlyList<TemporadaReadDTO>> ObtenerTodasAsync(CancellationToken cancellationToken = default) =>
        await Proyectar(db.Temporadas.AsNoTracking().OrderBy(t => t.Competicion.DeporteId).ThenBy(t => t.CompeticionId).ThenBy(t => t.Inicio)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TemporadaReadDTO>> ObtenerPorCompeticionAsync(long competicionId, CancellationToken cancellationToken = default) =>
        await Proyectar(db.Temporadas.AsNoTracking().Where(t => t.CompeticionId == competicionId).OrderBy(t => t.Inicio)).ToListAsync(cancellationToken);

    public Task<TemporadaReadDTO?> ObtenerAsync(long id, CancellationToken ct) =>
        Proyectar(db.Temporadas.AsNoTracking().Where(t => t.Id == id)).FirstOrDefaultAsync(ct);

    public Task<TemporadaReadDTO> CrearAsync(TemporadaCreateDTO dto, CancellationToken cancellationToken = default) => GuardarAsync(new(), dto, cancellationToken);

    public async Task<TemporadaReadDTO> ActualizarAsync(long id, TemporadaCreateDTO dto, CancellationToken ct)
    {
        var temporada = await BuscarAsync(id, ct);
        if (temporada.CompeticionId != dto.CompeticionId && (await db.Partidos.AnyAsync(p => p.TemporadaId == id, ct) ||
            await db.EquiposTemporada.AnyAsync(e => e.TemporadaId == id, ct)))
            throw new ConflictoDatosException("Una temporada con inscripciones o partidos conserva su competición.");
        if (temporada.Inicio.Date != dto.Inicio.Date || temporada.Fin.Date != dto.Fin.Date)
        {
            ValidarPeriodo(dto);
            var inicio = dto.Inicio.Date.AddHours(3);
            var fin = dto.Fin.Date.AddDays(1).AddHours(3);
            if (await db.Partidos.AnyAsync(p => p.TemporadaId == id && (p.ProgramadoEn < inicio || p.ProgramadoEn >= fin), ct))
                throw new ConflictoDatosException("El período indicado deja encuentros fuera de la temporada.");
        }
        return await GuardarAsync(temporada, dto, ct);
    }

    private async Task<TemporadaReadDTO> GuardarAsync(Temporada temporada, TemporadaCreateDTO dto, CancellationToken ct)
    {
        ValidarPeriodo(dto);
        if (dto.Estado is not ("borrador" or "en_curso" or "finalizada"))
            throw new ArgumentException("Indicá fechas válidas y un estado de temporada permitido.");
        if (!await db.Competiciones.AnyAsync(c => c.Id == dto.CompeticionId, ct))
            throw new ArgumentException("La competición elegida no existe.");
        if (await db.Temporadas.AnyAsync(t => t.Id != temporada.Id && t.CompeticionId == dto.CompeticionId && t.Etiqueta == dto.Etiqueta.Trim(), ct))
            throw new ConflictoDatosException("Ya existe una temporada con esa etiqueta en la competición.");
        ReglasClasificacion.Obtener(string.Empty, dto.ReglasJson, validar: true);
        temporada.CompeticionId = dto.CompeticionId;
        temporada.Etiqueta = dto.Etiqueta.Trim();
        temporada.Inicio = dto.Inicio;
        temporada.Fin = dto.Fin;
        temporada.Estado = dto.Estado;
        temporada.ReglasJson = dto.ReglasJson;
        if (temporada.Id == 0)
            db.Temporadas.Add(temporada);
        await db.SaveChangesAsync(ct);
        return (await ObtenerAsync(temporada.Id, ct))!;
    }

    public async Task EliminarAsync(long id, CancellationToken ct)
    {
        var temporada = await BuscarAsync(id, ct);
        if (await db.Partidos.AnyAsync(p => p.TemporadaId == id, ct) || await db.EquiposTemporada.AnyAsync(e => e.TemporadaId == id, ct))
            throw new ConflictoDatosException("La temporada tiene inscripciones o partidos.");
        db.Temporadas.Remove(temporada);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<EquipoReadDTO>> ListarEquiposAsync(long id, CancellationToken ct)
    {
        await BuscarAsync(id, ct);
        return await db.EquiposTemporada.AsNoTracking().Where(e => e.TemporadaId == id).OrderBy(e => e.Equipo.Nombre)
            .Select(e => new EquipoReadDTO { Id = e.EquipoId, Nombre = e.Equipo.Nombre, Slug = e.Equipo.Slug, UrlLogo = e.Equipo.UrlLogo, Region = e.Equipo.Region }).ToListAsync(ct);
    }

    public async Task InscribirAsync(long id, long equipoId, CancellationToken ct)
    {
        var temporada = await BuscarAsync(id, ct);
        if (temporada.Estado == "finalizada")
            throw new ConflictoDatosException("La temporada está cerrada.");
        if (!await db.Equipos.AnyAsync(e => e.Id == equipoId, ct))
            throw new KeyNotFoundException("Equipo inexistente.");
        if (await db.EquiposTemporada.AnyAsync(e => e.TemporadaId == id && e.EquipoId == equipoId, ct))
            return;
        db.EquiposTemporada.Add(new EquipoTemporada { TemporadaId = id, EquipoId = equipoId });
        await db.SaveChangesAsync(ct);
    }

    public Task RetirarAsync(long id, long equipoId, CancellationToken ct) => db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
    {
        db.ChangeTracker.Clear();
        await using var transaccion = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var temporada = await BuscarAsync(id, ct);
        if (temporada.Estado == "finalizada" || await db.Partidos.AnyAsync(p => p.TemporadaId == id && (p.EquipoLocalId == equipoId || p.EquipoVisitanteId == equipoId), ct))
            throw new ConflictoDatosException("No se puede retirar a un equipo con encuentros o de una temporada cerrada.");
        var inscripcion = await db.EquiposTemporada.SingleOrDefaultAsync(e => e.TemporadaId == id && e.EquipoId == equipoId, ct)
            ?? throw new KeyNotFoundException("Inscripción inexistente.");
        db.EquiposTemporada.Remove(inscripcion);
        await db.SaveChangesAsync(ct);
        await transaccion.CommitAsync(ct);
    });

    private async Task<Temporada> BuscarAsync(long id, CancellationToken ct) =>
        await db.Temporadas.FindAsync([id], ct) ?? throw new KeyNotFoundException("Temporada inexistente.");

    private static void ValidarPeriodo(TemporadaCreateDTO dto)
    {
        if (dto.Inicio.Year < 1000 || dto.Fin.Date < dto.Inicio.Date || dto.Fin.Date == DateTime.MaxValue.Date)
            throw new ArgumentException("Indicá un período válido para la temporada.");
    }
}
