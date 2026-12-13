using Microsoft.EntityFrameworkCore;
using Reporteros.Api.Data;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Models;

namespace Reporteros.Api.Services
{
    public class PartidoService : IPartidoService
    {
        private readonly AppDbContext _contexto;

        public PartidoService(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        internal static PartidoReadDTO Mapear(Partido p, bool interno = false)
        {
            var dudoso = !interno && ReglasPartido.Oficial(p.Estado) && !ReglasPartido.EsOficialValido(p, p.Temporada.Competicion.Deporte.Slug);
            return new PartidoReadDTO
            {
                Id = p.Id,
                TemporadaId = p.TemporadaId,
                CompeticionNombre = p.Temporada.Competicion.Nombre,
                DeporteNombre = p.Temporada.Competicion.Deporte.Nombre,
                EquipoLocalId = p.EquipoLocalId,
                EquipoLocalNombre = p.EquipoLocal.Nombre,
                EquipoVisitanteId = p.EquipoVisitanteId,
                EquipoVisitanteNombre = p.EquipoVisitante.Nombre,
                ProgramadoEn = p.ProgramadoEn,
                Estado = dudoso ? "provisional" : p.Estado,
                PuntosLocal = dudoso ? null : p.PuntosLocal,
                PuntosVisitante = dudoso ? null : p.PuntosVisitante,
                MejorDe = p.MejorDe,
                FuenteId = p.FuenteId,
                FuenteTitulo = p.Fuente?.Titulo,
                Version = p.Version,
                PublicadoEn = dudoso ? null : p.PublicadoEn,
                ActualizadoEn = p.ActualizadoEn
            };
        }

        private IQueryable<Partido> ConsultaBase() =>
            _contexto.Partidos
                .AsNoTracking()
                .Include(p => p.Temporada).ThenInclude(t => t.Competicion).ThenInclude(c => c.Deporte)
                .Include(p => p.EquipoLocal)
                .Include(p => p.EquipoVisitante)
                .Include(p => p.Fuente);

        public async Task<IReadOnlyList<PartidoReadDTO>> ObtenerPorTemporadaAsync(long temporadaId, CancellationToken cancellationToken = default)
        {
            var partidos = await ConsultaBase()
                .Where(p => p.TemporadaId == temporadaId)
                .OrderBy(p => p.ProgramadoEn)
                .ToListAsync(cancellationToken);

            return partidos.Select(p => Mapear(p)).ToList();
        }

        public async Task<PagedResult<PartidoReadDTO>> ObtenerPorTemporadaPaginadoAsync(long temporadaId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = ConsultaBase().Where(p => p.TemporadaId == temporadaId).OrderBy(p => p.ProgramadoEn);
            var totalItems = await query.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            var skip = (page - 1) * pageSize;

            var partidos = await query.Skip(skip).Take(pageSize).ToListAsync(cancellationToken);

            return new PagedResult<PartidoReadDTO>(
                partidos.Select(p => Mapear(p)).ToList(),
                page,
                pageSize,
                totalItems,
                totalPages
            );
        }

        public async Task<IReadOnlyList<PartidoReadDTO>> ObtenerPorFechaAsync(DateTime fecha, long? deporteId, CancellationToken cancellationToken = default)
        {
            if (fecha.Year < 1000 || fecha.Date == DateTime.MaxValue.Date || deporteId is <= 0)
                throw new ArgumentException("La fecha o la disciplina indicada no es válida.");
            var inicio = fecha.Date.AddHours(3);
            var fin = inicio.AddDays(1);

            var query = ConsultaBase().Where(p => p.ProgramadoEn >= inicio && p.ProgramadoEn < fin);

            if (deporteId.HasValue)
                query = query.Where(p => p.Temporada.Competicion.DeporteId == deporteId.Value);

            var partidos = await query.OrderBy(p => p.ProgramadoEn).ToListAsync(cancellationToken);
            return partidos.Select(p => Mapear(p)).ToList();
        }

        public async Task<PartidoReadDTO?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var partido = await ConsultaBase()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            return partido is null ? null : Mapear(partido);
        }

        public async Task<PartidoReadDTO> CrearAsync(PartidoCreateDTO dto, CancellationToken cancellationToken = default)
        {
            return await GuardarProgramacionAsync(null, dto, cancellationToken);
        }

        public Task<PartidoReadDTO> ActualizarAsync(long id, PartidoCreateDTO dto, CancellationToken cancellationToken = default) =>
            GuardarProgramacionAsync(id, dto, cancellationToken);

        public async Task<IReadOnlyList<PartidoReadDTO>> ObtenerParaMesaAsync(long temporadaId, CancellationToken ct) =>
            (await ConsultaBase().Where(p => p.TemporadaId == temporadaId).OrderBy(p => p.ProgramadoEn).ToListAsync(ct))
            .Select(p => Mapear(p, interno: true)).ToList();

        public async Task CancelarAsync(long id, int version, CancellationToken ct)
        {
            var partido = await _contexto.Partidos.FindAsync([id], ct) ?? throw new KeyNotFoundException("Encuentro inexistente.");
            if (partido.Version != version || partido.Estado is not ("programado" or "suspendido"))
                throw new ConflictoDatosException("El encuentro cambió o no está pendiente de jugarse.");
            partido.Estado = "cancelado";
            partido.Version++;
            partido.ActualizadoEn = DateTime.UtcNow;
            await _contexto.SaveChangesAsync(ct);
        }

        private async Task<PartidoReadDTO> GuardarProgramacionAsync(long? id, PartidoCreateDTO dto, CancellationToken cancellationToken)
        {
            if (dto.EquipoLocalId == dto.EquipoVisitanteId)
                throw new ArgumentException("El equipo local y el visitante no pueden ser el mismo.");

            if (dto.Estado is not ("programado" or "suspendido" or "cancelado") || dto.ProgramadoEn.Year < 1000)
                throw new ArgumentException("Indicá una fecha y un estado de programación válido.");

            var fecha = dto.ProgramadoEn.Kind == DateTimeKind.Local ? dto.ProgramadoEn.ToUniversalTime() : dto.ProgramadoEn;
            return await _contexto.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                _contexto.ChangeTracker.Clear();
                await using var transaccion = await _contexto.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);

                var temporada = await _contexto.Temporadas.Include(t => t.Competicion).ThenInclude(c => c.Deporte)
                    .Include(t => t.Competicion).ThenInclude(c => c.Juego)
                    .SingleOrDefaultAsync(t => t.Id == dto.TemporadaId, cancellationToken);
                if (temporada is null)
                    throw new KeyNotFoundException($"Temporada {dto.TemporadaId} no existe.");

                var diaUruguay = fecha.AddHours(-3).Date;
                if (temporada.Estado == "finalizada" || diaUruguay < temporada.Inicio.Date || diaUruguay > temporada.Fin.Date)
                    throw new ArgumentException("La fecha debe pertenecer a una temporada abierta.");

                var inscritos = await _contexto.EquiposTemporada.CountAsync(e => e.TemporadaId == dto.TemporadaId &&
                    (e.EquipoId == dto.EquipoLocalId || e.EquipoId == dto.EquipoVisitanteId), cancellationToken);
                if (inscritos != 2)
                    throw new ArgumentException("Ambos equipos deben estar inscritos en la temporada.");
                if (dto.MejorDe is { } serie && (temporada.Competicion.Deporte.Slug != "esports" || serie < 1 || serie % 2 == 0 || serie > 99))
                    throw new ArgumentException("Solo esports admite series al mejor de un número impar de mapas.");

                if (dto.FuenteId.HasValue)
                {
                    var fuente = await _contexto.Fuentes.FindAsync(new object[] { dto.FuenteId.Value }, cancellationToken);
                    if (fuente is null)
                        throw new KeyNotFoundException($"Fuente {dto.FuenteId.Value} no existe.");
                }

                if (await _contexto.Partidos.AnyAsync(p => p.Id != id && p.TemporadaId == dto.TemporadaId && p.ProgramadoEn == fecha &&
                        ((p.EquipoLocalId == dto.EquipoLocalId && p.EquipoVisitanteId == dto.EquipoVisitanteId) ||
                         (p.EquipoVisitanteId == dto.EquipoLocalId && p.EquipoLocalId == dto.EquipoVisitanteId)), cancellationToken))
                    throw new ConflictoDatosException("Ya existe un encuentro entre esos equipos en ese horario.");

                var partido = id.HasValue
                    ? await _contexto.Partidos.SingleOrDefaultAsync(p => p.Id == id, cancellationToken) ?? throw new KeyNotFoundException("Encuentro inexistente.")
                    : new Partido();
                if (id.HasValue && (partido.Version != dto.Version || partido.Estado is not ("programado" or "suspendido") || partido.PuntosLocal is not null || partido.PuntosVisitante is not null))
                    throw new ConflictoDatosException("El encuentro cambió o ya no se puede reprogramar.");
                partido.TemporadaId = dto.TemporadaId;
                partido.EquipoLocalId = dto.EquipoLocalId;
                partido.EquipoVisitanteId = dto.EquipoVisitanteId;
                partido.ProgramadoEn = fecha;
                partido.Estado = dto.Estado;
                partido.MejorDe = dto.MejorDe ?? (temporada.Competicion.Deporte.Slug == "esports" && temporada.Competicion.Juego?.Slug != "ea-sports-fc" ? 3 : null);
                partido.FuenteId = dto.FuenteId;
                partido.ActualizadoEn = DateTime.UtcNow;
                if (id.HasValue)
                    partido.Version++;
                else
                    _contexto.Partidos.Add(partido);
                await _contexto.SaveChangesAsync(cancellationToken);
                await transaccion.CommitAsync(cancellationToken);

                var creado = await ConsultaBase().FirstAsync(p => p.Id == partido.Id, cancellationToken);
                return Mapear(creado);
            });
        }

        public async Task<PartidoReadDTO> PublicarResultadoAsync(long id, long editorUsuarioId, PartidoResultadoDTO dto, CancellationToken cancellationToken = default)
        {
            var strategy = _contexto.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                _contexto.ChangeTracker.Clear();
                using var transaccion = await _contexto.Database.BeginTransactionAsync(cancellationToken);

                var partido = await _contexto.Partidos
                    .Include(p => p.Temporada).ThenInclude(t => t.Competicion).ThenInclude(c => c.Deporte)
                    .Include(p => p.EquipoLocal)
                    .Include(p => p.EquipoVisitante)
                    .Include(p => p.Fuente)
                    .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

                if (partido is null)
                    throw new KeyNotFoundException($"Partido {id} no existe.");

                var rol = await _contexto.Usuarios.Where(u => u.Id == editorUsuarioId).Select(u => u.Rol).SingleOrDefaultAsync(cancellationToken);
                if (rol is not ("admin" or "revisor") && (rol != "editor" || dto.Estado != "provisional" || ReglasPartido.Oficial(partido.Estado)))
                    throw new UnauthorizedAccessException();

                if (partido.Version != dto.Version)
                    throw new InvalidOperationException($"Conflicto de version: el partido esta en version {partido.Version}, se envio {dto.Version} (409).");

                if (dto.Estado != "provisional" && !ReglasPartido.Oficial(dto.Estado))
                    throw new ArgumentException("Estado de resultado inválido.");
                if (partido.Estado is "cancelado" or "suspendido" || ReglasPartido.Oficial(partido.Estado) && dto.Estado == "provisional" ||
                    dto.Estado == "corregido" && !ReglasPartido.Oficial(partido.Estado))
                    throw new InvalidOperationException("El estado actual del partido no admite esa transición.");
                if (!ReglasPartido.MarcadorValido(partido.Temporada.Competicion.Deporte.Slug, partido.MejorDe, dto.PuntosLocal, dto.PuntosVisitante, ReglasPartido.Oficial(dto.Estado)))
                    throw new ArgumentException("El marcador está incompleto o no respeta el reglamento de la disciplina.");
                if (dto.Motivo.Length > 500 || (ReglasPartido.Oficial(partido.Estado) && string.IsNullOrWhiteSpace(dto.Motivo)))
                    throw new ArgumentException("La corrección exige un motivo de hasta 500 caracteres.");

                var anterior = System.Text.Json.JsonSerializer.Serialize(new
                {
                    partido.PuntosLocal,
                    partido.PuntosVisitante,
                    partido.Estado,
                    partido.Version
                });

                partido.PuntosLocal = dto.PuntosLocal;
                partido.PuntosVisitante = dto.PuntosVisitante;
                partido.Estado = dto.Estado;
                partido.Version += 1;
                partido.ActualizadoEn = DateTime.UtcNow;
                if (ReglasPartido.Oficial(dto.Estado))
                    partido.PublicadoEn ??= DateTime.UtcNow;

                var revision = new RevisionResultado
                {
                    PartidoId = partido.Id,
                    EditorUsuarioId = editorUsuarioId,
                    AnteriorJson = anterior,
                    NuevoJson = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        partido.PuntosLocal,
                        partido.PuntosVisitante,
                        partido.Estado,
                        partido.Version
                    }),
                    Motivo = dto.Motivo,
                    CambiadoEn = DateTime.UtcNow
                };
                _contexto.RevisionesResultado.Add(revision);

                var auditoria = new RegistroAuditoria
                {
                    ActorUsuarioId = editorUsuarioId,
                    Accion = "publicar_resultado",
                    TipoEntidad = "Partido",
                    EntidadId = partido.Id,
                    OcurridoEn = DateTime.UtcNow,
                    DetallesJson = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        partido.PuntosLocal,
                        partido.PuntosVisitante,
                        partido.Estado,
                        Motivo = dto.Motivo
                    })
                };
                _contexto.RegistrosAuditoria.Add(auditoria);

                await _contexto.SaveChangesAsync(cancellationToken);
                await transaccion.CommitAsync(cancellationToken);

                return Mapear(partido, interno: true);
            });
        }
    }
}
