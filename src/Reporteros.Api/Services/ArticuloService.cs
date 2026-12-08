using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Reporteros.Api.Data;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Models;

namespace Reporteros.Api.Services;

public class ArticuloService(AppDbContext db) : IArticuloService
{
    private IQueryable<Articulo> Consulta => db.Articulos.Include(a => a.Autor).Include(a => a.ArticulosDeporte);

    public async Task<IReadOnlyList<ArticuloReadDTO>> ObtenerPublicadosAsync(CancellationToken cancellationToken = default) =>
        (await Consulta.AsNoTracking().Where(a => a.Estado == "publicado")
            .OrderByDescending(a => a.PublicadoEn).ToListAsync(cancellationToken)).Select(a => Mapear(a)).ToList();

    public async Task<ArticuloReadDTO?> ObtenerPorSlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var articulo = await Consulta.AsNoTracking().SingleOrDefaultAsync(a => a.Slug == slug && a.Estado == "publicado", cancellationToken);
        return articulo is null ? null : Mapear(articulo);
    }

    public async Task<IReadOnlyList<ArticuloReadDTO>> ObtenerMesaAsync(long actorId, string rol, CancellationToken ct)
    {
        var consulta = Consulta.AsNoTracking();
        consulta = rol switch
        {
            "admin" => consulta,
            "editor" => consulta.Where(a => a.AutorUsuarioId == actorId),
            "revisor" => consulta.Where(a => a.Estado != "borrador"),
            _ => throw new UnauthorizedAccessException()
        };
        return (await consulta.OrderByDescending(a => a.ActualizadoEn).ToListAsync(ct)).Select(a => Mapear(a, internos: true)).ToList();
    }

    public Task<ArticuloReadDTO> CrearBorradorAsync(ArticuloCreateDTO dto, long autorUsuarioId, CancellationToken cancellationToken = default) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaccion = await db.Database.BeginTransactionAsync(cancellationToken);
            var autor = await db.Usuarios.SingleOrDefaultAsync(u => u.Id == autorUsuarioId && u.Activo, cancellationToken);
            if (autor?.Rol is not ("admin" or "editor"))
                throw new UnauthorizedAccessException();
            var articulo = new Articulo { AutorUsuarioId = autorUsuarioId, Autor = autor };
            await AplicarContenidoAsync(articulo, dto, cancellationToken);
            db.Articulos.Add(articulo);
            await db.SaveChangesAsync(cancellationToken);
            db.RegistrosAuditoria.Add(Auditar(articulo, autorUsuarioId, "crear_borrador", null, null));
            await db.SaveChangesAsync(cancellationToken);
            await transaccion.CommitAsync(cancellationToken);
            return Mapear(articulo, internos: true);
        });

    public async Task<ArticuloReadDTO> EditarAsync(long id, long actorId, string rol, ArticuloEditarDTO dto, CancellationToken ct)
    {
        var articulo = await CargarAsync(id, dto.Version, ct);
        VerificarAutor(articulo, actorId, rol);
        if (articulo.Estado is not ("borrador" or "rechazado"))
            throw new ConflictoDatosException("Solo se pueden editar borradores o notas rechazadas.");
        var anterior = articulo.Estado;
        await AplicarContenidoAsync(articulo, dto, ct);
        articulo.Estado = "borrador";
        return await GuardarAsync(articulo, actorId, "editar_borrador", anterior, null, ct);
    }

    public async Task<ArticuloReadDTO> EnviarAsync(long id, long actorId, string rol, int version, CancellationToken ct)
    {
        var articulo = await CargarAsync(id, version, ct);
        VerificarAutor(articulo, actorId, rol);
        if (articulo.Estado is not ("borrador" or "rechazado"))
            throw new ConflictoDatosException("La nota debe estar en borrador o rechazada.");
        if (articulo.ArticulosDeporte.Count == 0)
            throw new ArgumentException("Asigná al menos una disciplina antes de enviar la nota.");
        var anterior = articulo.Estado;
        articulo.Estado = "en_revision";
        return await GuardarAsync(articulo, actorId, "enviar_revision", anterior, null, ct);
    }

    public async Task<ArticuloReadDTO> RevisarAsync(long id, long actorId, string rol, ArticuloDecisionDTO dto, CancellationToken ct)
    {
        var articulo = await CargarAsync(id, dto.Version, ct);
        if (rol is not ("admin" or "revisor") || articulo.AutorUsuarioId == actorId)
            throw new UnauthorizedAccessException();
        if (articulo.Estado != "en_revision")
            throw new ConflictoDatosException("La nota no está pendiente de revisión.");
        var motivo = dto.Motivo?.Trim();
        if (dto.Aprobar is null || dto.Aprobar == false && string.IsNullOrEmpty(motivo))
            throw new ArgumentException("El rechazo requiere un motivo.");
        articulo.Estado = dto.Aprobar.Value ? "aprobado" : "rechazado";
        articulo.MotivoRechazo = dto.Aprobar.Value ? null : motivo;
        return await GuardarAsync(articulo, actorId, dto.Aprobar.Value ? "aprobar" : "rechazar", "en_revision", motivo, ct);
    }

    public async Task<ArticuloReadDTO> PublicarAsync(long id, long actorId, string rol, int? version, CancellationToken ct)
    {
        if (rol is not ("admin" or "revisor"))
            throw new UnauthorizedAccessException();
        var articulo = await CargarAsync(id, version, ct);
        if (articulo.Estado == "publicado")
            return Mapear(articulo, internos: true);
        if (articulo.Estado != "aprobado")
            throw new ConflictoDatosException("La nota necesita una revisión aprobada antes de publicarse.");
        articulo.Estado = "publicado";
        articulo.PublicadoEn = DateTime.UtcNow;
        return await GuardarAsync(articulo, actorId, "publicar", "aprobado", null, ct);
    }

    public async Task ArchivarAsync(long id, long actorId, string rol, int version, CancellationToken ct)
    {
        var articulo = await CargarAsync(id, version, ct);
        if (rol is not ("admin" or "revisor") && !(rol == "editor" && articulo.AutorUsuarioId == actorId && articulo.Estado is "borrador" or "rechazado"))
            throw new UnauthorizedAccessException();
        if (articulo.Estado == "archivado")
            return;
        var anterior = articulo.Estado;
        articulo.Estado = "archivado";
        await GuardarAsync(articulo, actorId, "archivar", anterior, null, ct);
    }

    private async Task<Articulo> CargarAsync(long id, int? version, CancellationToken ct)
    {
        var articulo = await Consulta.SingleOrDefaultAsync(a => a.Id == id, ct) ?? throw new KeyNotFoundException("La crónica no existe.");
        if (version.HasValue && articulo.Version != version)
            throw new ConflictoDatosException("La crónica cambió. Volvé a cargarla.");
        return articulo;
    }

    private static void VerificarAutor(Articulo articulo, long actorId, string rol)
    {
        if (rol != "admin" && (rol != "editor" || articulo.AutorUsuarioId != actorId))
            throw new UnauthorizedAccessException();
    }

    private async Task AplicarContenidoAsync(Articulo articulo, ArticuloCreateDTO dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Titulo) || string.IsNullOrWhiteSpace(dto.Resumen) || string.IsNullOrWhiteSpace(dto.Cuerpo))
            throw new ArgumentException("El título, el resumen y el cuerpo son obligatorios.");
        if (await db.Articulos.AnyAsync(a => a.Id != articulo.Id && a.Slug == dto.Slug, ct))
            throw new ConflictoDatosException("Ya existe una crónica con ese slug.");
        var deportes = dto.DeporteIds.Distinct().ToArray();
        if (deportes.Length == 0 || await db.Deportes.CountAsync(d => deportes.Contains(d.Id), ct) != deportes.Length)
            throw new ArgumentException("Seleccioná disciplinas existentes.");
        articulo.Slug = dto.Slug;
        articulo.Titulo = dto.Titulo.Trim();
        articulo.Resumen = dto.Resumen.Trim();
        articulo.Cuerpo = dto.Cuerpo.Trim();
        foreach (var relacion in articulo.ArticulosDeporte.Where(d => !deportes.Contains(d.DeporteId)).ToList())
            articulo.ArticulosDeporte.Remove(relacion);
        foreach (var deporte in deportes.Where(id => articulo.ArticulosDeporte.All(d => d.DeporteId != id)))
            articulo.ArticulosDeporte.Add(new ArticuloDeporte { DeporteId = deporte });
    }

    private async Task<ArticuloReadDTO> GuardarAsync(Articulo articulo, long actorId, string accion, string anterior, string? motivo, CancellationToken ct)
    {
        articulo.Version++;
        articulo.ActualizadoEn = DateTime.UtcNow;
        db.RegistrosAuditoria.Add(Auditar(articulo, actorId, accion, anterior, motivo));
        await db.SaveChangesAsync(ct);
        return Mapear(articulo, internos: true);
    }

    private static RegistroAuditoria Auditar(Articulo articulo, long actorId, string accion, string? anterior, string? motivo) => new()
    {
        ActorUsuarioId = actorId,
        Accion = accion,
        TipoEntidad = "Articulo",
        EntidadId = articulo.Id,
        DetallesJson = JsonSerializer.Serialize(new { anterior, articulo.Estado, articulo.Version, motivo })
    };

    private static ArticuloReadDTO Mapear(Articulo articulo, bool internos = false) => new()
    {
        Id = articulo.Id,
        AutorUsuarioId = articulo.AutorUsuarioId,
        AutorNombre = articulo.Autor.NombreMostrado,
        Slug = articulo.Slug,
        Titulo = articulo.Titulo,
        Resumen = articulo.Resumen,
        Cuerpo = articulo.Cuerpo,
        Estado = articulo.Estado,
        Version = articulo.Version,
        MotivoRechazo = internos ? articulo.MotivoRechazo : null,
        DeporteIds = articulo.ArticulosDeporte.Select(d => d.DeporteId).Order().ToList(),
        PublicadoEn = articulo.PublicadoEn,
        ActualizadoEn = articulo.ActualizadoEn
    };
}
