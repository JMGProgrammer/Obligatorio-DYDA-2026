using Microsoft.EntityFrameworkCore;
using Reporteros.Api.Data;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Models;

namespace Reporteros.Api.Services;

public sealed class ReferenciasService(AppDbContext db) : IReferenciasService
{
    public async Task<IReadOnlyList<JuegoDTO>> JuegosAsync(CancellationToken ct) =>
        await db.Juegos.AsNoTracking().OrderBy(j => j.Nombre).Select(j => new JuegoDTO { Id = j.Id, DeporteId = j.DeporteId, Nombre = j.Nombre, Slug = j.Slug }).ToListAsync(ct);

    public async Task<IReadOnlyList<FuenteDTO>> FuentesAsync(CancellationToken ct) =>
        await db.Fuentes.AsNoTracking().OrderBy(f => f.Titulo).Select(f => new FuenteDTO
        {
            Id = f.Id,
            Titulo = f.Titulo,
            Url = f.Url,
            CapturadoEn = f.CapturadoEn,
            Confianza = f.Confianza,
            Atribucion = f.Atribucion
        }).ToListAsync(ct);

    public async Task<JuegoDTO> GuardarJuegoAsync(long? id, JuegoDTO dto, CancellationToken ct)
    {
        var juego = id.HasValue ? await db.Juegos.FindAsync([id.Value], ct) ?? throw new KeyNotFoundException("Juego inexistente.") : new Juego();
        if (!await db.Deportes.AnyAsync(d => d.Id == dto.DeporteId && d.Slug == "esports", ct))
            throw new ArgumentException("Los videojuegos deben corresponder a esports.");
        if (await db.Juegos.AnyAsync(j => j.Id != juego.Id && j.Slug == dto.Slug, ct))
            throw new ConflictoDatosException("Ya existe un juego con ese slug.");
        juego.DeporteId = dto.DeporteId;
        juego.Nombre = dto.Nombre.Trim();
        juego.Slug = dto.Slug;
        if (id is null)
            db.Juegos.Add(juego);
        await db.SaveChangesAsync(ct);
        return new JuegoDTO { Id = juego.Id, DeporteId = juego.DeporteId, Nombre = juego.Nombre, Slug = juego.Slug };
    }

    public async Task<FuenteDTO> GuardarFuenteAsync(long? id, FuenteDTO dto, CancellationToken ct)
    {
        var fuente = id.HasValue ? await db.Fuentes.FindAsync([id.Value], ct) ?? throw new KeyNotFoundException("Fuente inexistente.") : new Fuente();
        if (dto.Url is { Length: > 0 } && (!Uri.TryCreate(dto.Url, UriKind.Absolute, out var url) || url.Scheme is not ("http" or "https")))
            throw new ArgumentException("La URL de la fuente debe usar HTTP o HTTPS.");
        fuente.Titulo = dto.Titulo.Trim();
        fuente.Url = dto.Url?.Trim();
        fuente.CapturadoEn = dto.CapturadoEn;
        fuente.Confianza = dto.Confianza;
        fuente.Atribucion = dto.Atribucion;
        if (id is null)
            db.Fuentes.Add(fuente);
        await db.SaveChangesAsync(ct);
        dto.Id = fuente.Id;
        return dto;
    }

    public async Task EliminarJuegoAsync(long id, CancellationToken ct)
    {
        var juego = await db.Juegos.FindAsync([id], ct) ?? throw new KeyNotFoundException("Juego inexistente.");
        if (await db.Competiciones.AnyAsync(c => c.JuegoId == id, ct))
            throw new ConflictoDatosException("Hay competiciones que utilizan ese juego.");
        db.Juegos.Remove(juego);
        await db.SaveChangesAsync(ct);
    }

    public async Task EliminarFuenteAsync(long id, CancellationToken ct)
    {
        var fuente = await db.Fuentes.FindAsync([id], ct) ?? throw new KeyNotFoundException("Fuente inexistente.");
        if (await db.Partidos.AnyAsync(p => p.FuenteId == id, ct))
            throw new ConflictoDatosException("Hay partidos asociados a esa fuente.");
        db.Fuentes.Remove(fuente);
        await db.SaveChangesAsync(ct);
    }
}
