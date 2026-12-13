using Microsoft.EntityFrameworkCore;
using Reporteros.Api.Data;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Models;

namespace Reporteros.Api.Services
{
    public class CompeticionService : ICompeticionService
    {
        private readonly AppDbContext _contexto;

        public CompeticionService(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<IReadOnlyList<CompeticionReadDTO>> ObtenerTodasAsync(CancellationToken cancellationToken = default)
        {
            return await _contexto.Competiciones
                .AsNoTracking()
                .Include(c => c.Deporte)
                .Include(c => c.Juego)
                .OrderBy(c => c.Nombre)
                .Select(c => new CompeticionReadDTO
                {
                    Id = c.Id,
                    DeporteId = c.DeporteId,
                    DeporteNombre = c.Deporte.Nombre,
                    JuegoId = c.JuegoId,
                    JuegoNombre = c.Juego != null ? c.Juego.Nombre : null,
                    Nombre = c.Nombre,
                    Ambito = c.Ambito,
                    Formato = c.Formato,
                    UrlLogo = c.UrlLogo,
                    SourceUrl = c.SourceUrl,
                    SourceStatus = c.SourceStatus,
                    EditorialStatus = c.EditorialStatus,
                    LastVerifiedAt = c.LastVerifiedAt
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<CompeticionReadDTO?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _contexto.Competiciones
                .AsNoTracking()
                .Include(c => c.Deporte)
                .Include(c => c.Juego)
                .Where(c => c.Id == id)
                .Select(c => new CompeticionReadDTO
                {
                    Id = c.Id,
                    DeporteId = c.DeporteId,
                    DeporteNombre = c.Deporte.Nombre,
                    JuegoId = c.JuegoId,
                    JuegoNombre = c.Juego != null ? c.Juego.Nombre : null,
                    Nombre = c.Nombre,
                    Ambito = c.Ambito,
                    Formato = c.Formato,
                    UrlLogo = c.UrlLogo,
                    SourceUrl = c.SourceUrl,
                    SourceStatus = c.SourceStatus,
                    EditorialStatus = c.EditorialStatus,
                    LastVerifiedAt = c.LastVerifiedAt
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<CompeticionReadDTO> CrearAsync(CompeticionCreateDTO dto, CancellationToken cancellationToken = default) => GuardarAsync(new(), dto, cancellationToken);

        public async Task<CompeticionReadDTO> ActualizarAsync(long id, CompeticionCreateDTO dto, CancellationToken ct)
        {
            var item = await _contexto.Competiciones.FindAsync([id], ct) ?? throw new KeyNotFoundException("Competición inexistente.");
            if ((item.DeporteId != dto.DeporteId || item.JuegoId != dto.JuegoId) && await _contexto.Temporadas.AnyAsync(t => t.CompeticionId == id, ct))
                throw new ConflictoDatosException("El deporte y el juego de una competición con temporadas deben conservarse.");
            return await GuardarAsync(item, dto, ct);
        }

        public async Task EliminarAsync(long id, CancellationToken ct)
        {
            var item = await _contexto.Competiciones.FindAsync([id], ct) ?? throw new KeyNotFoundException("Competición inexistente.");
            if (await _contexto.Temporadas.AnyAsync(t => t.CompeticionId == id, ct))
                throw new ConflictoDatosException("La competición tiene temporadas y no puede eliminarse.");
            _contexto.Competiciones.Remove(item);
            await _contexto.SaveChangesAsync(ct);
        }

        private async Task<CompeticionReadDTO> GuardarAsync(Competicion competicion, CompeticionCreateDTO dto, CancellationToken cancellationToken)
        {
            var deporte = await _contexto.Deportes.FindAsync(new object[] { dto.DeporteId }, cancellationToken);
            if (deporte is null)
                throw new KeyNotFoundException($"Deporte {dto.DeporteId} no existe.");

            if (deporte.Slug == "esports" && dto.JuegoId is null)
                throw new ArgumentException("Seleccioná el videojuego de la competición de esports.");
            if (dto.JuegoId.HasValue)
            {
                var juego = await _contexto.Juegos.FindAsync(new object[] { dto.JuegoId.Value }, cancellationToken);
                if (juego is null || juego.DeporteId != dto.DeporteId)
                    throw new ArgumentException("El juego elegido no corresponde al deporte.");
            }

            competicion.DeporteId = dto.DeporteId;
            competicion.JuegoId = dto.JuegoId;
            competicion.Nombre = dto.Nombre.Trim();
            competicion.Ambito = dto.Ambito.Trim();
            competicion.Formato = dto.Formato.Trim().ToLowerInvariant();
            competicion.UrlLogo = string.IsNullOrWhiteSpace(dto.UrlLogo) ? null : dto.UrlLogo.Trim();
            if (competicion.Id == 0)
                _contexto.Competiciones.Add(competicion);
            await _contexto.SaveChangesAsync(cancellationToken);

            return (await ObtenerPorIdAsync(competicion.Id, cancellationToken))!;
        }
    }
}
