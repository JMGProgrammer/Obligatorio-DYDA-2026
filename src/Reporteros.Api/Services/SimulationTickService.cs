using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Reporteros.Api.Data;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Models;
using Reporteros.Api.Options;

namespace Reporteros.Api.Services
{
    public class SimulationTickService : ISimulationTickService
    {
        private readonly AppDbContext _db;
        private readonly IFixtureGeneratorService _fixtureGenerator;
        private readonly INewsGeneratorService _newsGenerator;
        private readonly SimulacionOptions _options;

        public SimulationTickService(
            AppDbContext db,
            IFixtureGeneratorService fixtureGenerator,
            INewsGeneratorService newsGenerator,
            IOptions<SimulacionOptions> options)
        {
            _db = db;
            _fixtureGenerator = fixtureGenerator;
            _newsGenerator = newsGenerator;
            _options = options.Value;
        }

        public async Task<EstadoSimulacionReadDTO> ObtenerEstadoAsync(CancellationToken ct = default)
        {
            var estado = await _db.EstadosSimulacion.AsNoTracking().FirstOrDefaultAsync(e => e.Id == 1, ct) ?? EstadoInicial();
            return await MapearEstadoAsync(estado, ct);
        }

        public async Task<EstadoSimulacionReadDTO> ActualizarConfigAsync(SimulacionConfigUpdateDTO dto, CancellationToken ct = default)
        {
            var estado = await ObtenerOCrearEstadoAsync(ct);

            if (dto.Activa.HasValue)
                estado.Activa = dto.Activa.Value;
            if (dto.VelocidadMultiplicador.HasValue && dto.VelocidadMultiplicador.Value >= 1 && dto.VelocidadMultiplicador.Value <= 10080)
                estado.VelocidadMultiplicador = dto.VelocidadMultiplicador.Value;
            if (dto.AutoGenerarFixtures.HasValue)
                estado.AutoGenerarFixtures = dto.AutoGenerarFixtures.Value;
            if (dto.AutoPublicarNoticias.HasValue)
                estado.AutoPublicarNoticias = dto.AutoPublicarNoticias.Value;
            if (dto.FechaSimuladaActual.HasValue)
                estado.FechaSimuladaActual = DateTime.SpecifyKind(dto.FechaSimuladaActual.Value, DateTimeKind.Utc);

            estado.UltimaEjecucionReal = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            return await MapearEstadoAsync(estado, ct);
        }

        public async Task<SimulacionTickResultDTO> AvanzarAsync(TimeSpan delta, CancellationToken ct = default)
        {
            var estado = await ObtenerOCrearEstadoAsync(ct);
            if (delta <= TimeSpan.Zero)
                delta = TimeSpan.FromHours(1);

            estado.FechaSimuladaActual = DateTime.SpecifyKind(estado.FechaSimuladaActual.Add(delta), DateTimeKind.Utc);
            estado.UltimaEjecucionReal = DateTime.UtcNow;

            return await ProcesarEnFechaAsync(estado, ct);
        }

        public async Task<SimulacionTickResultDTO> ReiniciarAsync(CancellationToken ct = default)
        {
            var ahora = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
            var estado = await ObtenerOCrearEstadoAsync(ct);
            estado.FechaSimuladaActual = ahora;
            estado.UltimaEjecucionReal = ahora;

            // 1. Finalizar partidos del pasado que aún estén pendientes (programado / en_juego / provisional)
            var partidosPasados = await _db.Partidos
                .Where(p => p.FuenteId == _options.FuenteSimulacionId &&
                            p.ProgramadoEn < ahora &&
                            (p.Estado == "programado" || p.Estado == "en_juego" || p.Estado == "provisional"))
                .ToListAsync(ct);

            var finalizados = 0;
            foreach (var p in partidosPasados)
            {
                p.Estado = "finalizado";
                p.PublicadoEn = ahora;
                p.ActualizadoEn = ahora;
                p.Version++;
                finalizados++;
            }

            estado.TotalPartidosSimulados += finalizados;

            // 2. Regenerar fixtures para temporadas en_curso a partir de ahora (fechas futuras)
            var fixturesGenerados = 0;
            var temporadasActivas = await _db.Temporadas
                .Where(t => t.Estado == "en_curso")
                .ToListAsync(ct);

            foreach (var temporada in temporadasActivas)
            {
                fixturesGenerados += await _fixtureGenerator.GenerarFixtureTemporadaAsync(
                    temporada.Id, ahora, 2, ct);
            }

            await _db.SaveChangesAsync(ct);

            return new SimulacionTickResultDTO
            {
                FechaSimuladaActual = estado.FechaSimuladaActual,
                PartidosFinalizados = finalizados,
                FixturesGenerados = fixturesGenerados
            };
        }

        public async Task<SimulacionTickResultDTO> ProcesarTickAutomaticoAsync(CancellationToken ct = default)
        {
            var estado = await ObtenerOCrearEstadoAsync(ct);
            if (!estado.Activa)
            {
                return new SimulacionTickResultDTO
                {
                    FechaSimuladaActual = estado.FechaSimuladaActual
                };
            }

            var ahoraReal = DateTime.UtcNow;
            var deltaReal = ahoraReal - estado.UltimaEjecucionReal;
            if (deltaReal < TimeSpan.Zero)
                deltaReal = TimeSpan.Zero;

            var avanceSimulado = TimeSpan.FromTicks(deltaReal.Ticks * Math.Max(1, estado.VelocidadMultiplicador));
            estado.FechaSimuladaActual = DateTime.SpecifyKind(estado.FechaSimuladaActual.Add(avanceSimulado), DateTimeKind.Utc);
            estado.UltimaEjecucionReal = ahoraReal;

            return await ProcesarEnFechaAsync(estado, ct);
        }

        private async Task<SimulacionTickResultDTO> ProcesarEnFechaAsync(EstadoSimulacion estado, CancellationToken ct)
        {
            var ahoraSimulado = estado.FechaSimuladaActual;
            var result = new SimulacionTickResultDTO
            {
                FechaSimuladaActual = ahoraSimulado
            };

            if (estado.AutoGenerarFixtures)
            {
                result.FixturesGenerados = await _fixtureGenerator.GenerarFixtureSiFaltaAsync(ahoraSimulado, ct);
            }

            var partidosActivos = await _db.Partidos
                .Include(p => p.Temporada)
                    .ThenInclude(t => t.Competicion)
                        .ThenInclude(c => c.Deporte)
                .Include(p => p.Eventos)
                .Where(p => p.FuenteId == _options.FuenteSimulacionId &&
                    (p.Estado == "programado" || p.Estado == "en_juego" || p.Estado == "provisional"))
                .OrderBy(p => p.ProgramadoEn)
                .ToListAsync(ct);

            var finalizadosEnEsteTick = new List<Partido>();

            foreach (var p in partidosActivos)
            {
                var deporteSlug = p.Temporada.Competicion.Deporte.Slug;
                var regla = _options.ReglasPorDeporte.TryGetValue(deporteSlug, out var r)
                    ? r
                    : new ReglaDeporteOptions();

                var minutosTranscurridos = (ahoraSimulado - p.ProgramadoEn).TotalMinutes;
                if (minutosTranscurridos < 0)
                    continue;

                if (p.Estado == "programado")
                {
                    var rng = new Random(HashCode.Combine(p.Id, p.ProgramadoEn.DayOfYear));
                    if (string.Equals(deporteSlug, "futbol", StringComparison.OrdinalIgnoreCase) &&
                        rng.NextDouble() * 100.0 < _options.ProbabilidadSuspensionPorcentaje)
                    {
                        p.Estado = "suspendido";
                        p.ActualizadoEn = ahoraSimulado;
                        continue;
                    }

                    p.Estado = "en_juego";
                    p.PuntosLocal ??= 0;
                    p.PuntosVisitante ??= 0;
                    p.FuenteId ??= _options.FuenteSimulacionId;
                    p.ActualizadoEn = ahoraSimulado;
                    result.PartidosIniciados++;
                }

                if (p.Estado == "en_juego")
                {
                    result.EventosGenerados += SimularProgresoEnVivo(p, deporteSlug, regla, minutosTranscurridos);
                    p.ActualizadoEn = ahoraSimulado;

                    if (minutosTranscurridos >= regla.DuracionMinutos)
                    {
                        if (minutosTranscurridos < regla.DuracionMinutos + _options.MinutosMargenProvisional)
                        {
                            p.Estado = "provisional";
                        }
                        else
                        {
                            FinalizarPartido(p, deporteSlug, ahoraSimulado);
                            finalizadosEnEsteTick.Add(p);
                            result.PartidosFinalizados++;
                        }
                    }
                }
                else if (p.Estado == "provisional" &&
                         p.FuenteId == _options.FuenteSimulacionId &&
                         minutosTranscurridos >= regla.DuracionMinutos + _options.MinutosMargenProvisional)
                {
                    FinalizarPartido(p, deporteSlug, ahoraSimulado);
                    finalizadosEnEsteTick.Add(p);
                    result.PartidosFinalizados++;
                }
            }

            estado.TotalPartidosSimulados += result.PartidosFinalizados;
            await _db.SaveChangesAsync(ct);

            result.NoticiasGeneradas = await _newsGenerator.GenerarNoticiasParaTickAsync(
                ahoraSimulado,
                estado.AutoPublicarNoticias,
                finalizadosEnEsteTick,
                ct);

            if (result.NoticiasGeneradas > 0)
            {
                estado.TotalNoticiasGeneradas += result.NoticiasGeneradas;
                await _db.SaveChangesAsync(ct);
            }

            return result;
        }

        private int SimularProgresoEnVivo(
            Partido p,
            string deporteSlug,
            ReglaDeporteOptions regla,
            double minutosTranscurridos)
        {
            var rng = new Random(HashCode.Combine(p.Id, p.TemporadaId, 42));
            var eventosNuevos = 0;

            if (string.Equals(deporteSlug, "futbol", StringComparison.OrdinalIgnoreCase))
            {
                var minutoActual = Math.Clamp((int)minutosTranscurridos, 1, 90);
                var totalGolesLocal = rng.Next(regla.MarcadorMinimo, regla.MarcadorMaximo + 1);
                var totalGolesVisit = rng.Next(regla.MarcadorMinimo, regla.MarcadorMaximo + 1);

                var golesLocalMinutos = Enumerable.Range(0, totalGolesLocal)
                    .Select(_ => rng.Next(2, 90))
                    .OrderBy(m => m)
                    .ToList();
                var golesVisitMinutos = Enumerable.Range(0, totalGolesVisit)
                    .Select(_ => rng.Next(2, 90))
                    .OrderBy(m => m)
                    .ToList();

                var golesLocalHastaAhora = golesLocalMinutos.Count(m => m <= minutoActual);
                var golesVisitHastaAhora = golesVisitMinutos.Count(m => m <= minutoActual);

                p.PuntosLocal = golesLocalHastaAhora;
                p.PuntosVisitante = golesVisitHastaAhora;

                var golesRegistrados = p.Eventos.Count(e => e.TipoEvento == "gol");
                var golesTotalesHastaAhora = golesLocalHastaAhora + golesVisitHastaAhora;
                for (var i = golesRegistrados; i < golesTotalesHastaAhora; i++)
                {
                    p.Eventos.Add(new EventoPartido
                    {
                        PartidoId = p.Id,
                        TipoEvento = "gol",
                        MinutoORonda = minutoActual.ToString()
                    });
                    eventosNuevos++;
                }
            }
            else if (string.Equals(deporteSlug, "basquetbol", StringComparison.OrdinalIgnoreCase))
            {
                var cuartosCompletos = Math.Clamp((int)(minutosTranscurridos / 25.0), 1, 4);
                var ptsLocalFinal = rng.Next(regla.MarcadorMinimo, regla.MarcadorMaximo + 1);
                var ptsVisitFinal = rng.Next(regla.MarcadorMinimo, regla.MarcadorMaximo + 1);
                if (ptsLocalFinal == ptsVisitFinal)
                    ptsLocalFinal += 2; // en básquetbol no hay empate

                p.PuntosLocal = (int)Math.Round(ptsLocalFinal * (cuartosCompletos / 4.0));
                p.PuntosVisitante = (int)Math.Round(ptsVisitFinal * (cuartosCompletos / 4.0));

                var cuartosRegistrados = p.Eventos.Count(e => e.TipoEvento == "canastro");
                for (var q = cuartosRegistrados + 1; q <= cuartosCompletos; q++)
                {
                    p.Eventos.Add(new EventoPartido
                    {
                        PartidoId = p.Id,
                        TipoEvento = "canastro",
                        MinutoORonda = $"Q{q}"
                    });
                    eventosNuevos++;
                }
            }
            else
            {
                // Esports (BO3 o BO1)
                var mejorDe = p.MejorDe ?? 3;
                var rondasParaGanar = (mejorDe / 2) + 1;
                var ganaLocal = rng.Next(2) == 0;
                var mapasPerdedor = rng.Next(0, rondasParaGanar);

                var finalLocal = ganaLocal ? rondasParaGanar : mapasPerdedor;
                var finalVisit = ganaLocal ? mapasPerdedor : rondasParaGanar;
                var totalMapas = finalLocal + finalVisit;
                var mapasHastaAhora = Math.Clamp((int)(minutosTranscurridos / 40.0) + 1, 1, totalMapas);

                var mapasGanador = Math.Min(rondasParaGanar - 1, Math.Max((mapasHastaAhora + 1) / 2, mapasHastaAhora - mapasPerdedor));
                if (mapasHastaAhora == totalMapas)
                    mapasGanador = rondasParaGanar;
                var mapasDelOtroEquipo = mapasHastaAhora - mapasGanador;
                p.PuntosLocal = ganaLocal ? mapasGanador : mapasDelOtroEquipo;
                p.PuntosVisitante = ganaLocal ? mapasDelOtroEquipo : mapasGanador;

                var rondasRegistradas = p.Eventos.Count(e => e.TipoEvento == "ronda");
                for (var r = rondasRegistradas + 1; r <= mapasHastaAhora; r++)
                {
                    p.Eventos.Add(new EventoPartido
                    {
                        PartidoId = p.Id,
                        TipoEvento = "ronda",
                        MinutoORonda = r.ToString()
                    });
                    eventosNuevos++;
                }
            }

            return eventosNuevos;
        }

        private void FinalizarPartido(Partido p, string deporteSlug, DateTime ahoraSimulado)
        {
            // Asegurar marcador completo al finalizar
            var regla = _options.ReglasPorDeporte.TryGetValue(deporteSlug, out var r)
                ? r
                : new ReglaDeporteOptions();
            var duracion = deporteSlug == "esports" ? Math.Max(regla.DuracionMinutos, (p.MejorDe ?? 3) * 40) : regla.DuracionMinutos;
            SimularProgresoEnVivo(p, deporteSlug, regla, duracion + 10);

            p.Estado = "finalizado";
            p.PublicadoEn = ahoraSimulado;
            p.ActualizadoEn = ahoraSimulado;
            p.Version++;

            _db.RegistrosAuditoria.Add(new RegistroAuditoria
            {
                ActorUsuarioId = _options.AutorNoticiasUsuarioId,
                Accion = "simular_resultado",
                TipoEntidad = "Partido",
                EntidadId = p.Id,
                OcurridoEn = ahoraSimulado
            });
        }

        private async Task<EstadoSimulacion> ObtenerOCrearEstadoAsync(CancellationToken ct)
        {
            var estado = await _db.EstadosSimulacion.FirstOrDefaultAsync(e => e.Id == 1, ct);
            if (estado is not null)
                return estado;

            estado = EstadoInicial();
            _db.EstadosSimulacion.Add(estado);
            await _db.SaveChangesAsync(ct);
            return estado;
        }

        private EstadoSimulacion EstadoInicial() => new()
        {
            Id = 1,
            Activa = _options.Activa,
            FechaSimuladaActual = DateTime.UtcNow,
            VelocidadMultiplicador = Math.Max(1, _options.VelocidadMultiplicador),
            UltimaEjecucionReal = DateTime.UtcNow,
            AutoGenerarFixtures = _options.AutoGenerarFixtures,
            AutoPublicarNoticias = _options.AutoPublicarNoticias
        };

        private async Task<EstadoSimulacionReadDTO> MapearEstadoAsync(EstadoSimulacion estado, CancellationToken ct)
        {
            var enJuego = await _db.Partidos.CountAsync(p => p.Estado == "en_juego", ct);
            var programados = await _db.Partidos.CountAsync(p => p.Estado == "programado", ct);

            return new EstadoSimulacionReadDTO
            {
                Activa = estado.Activa,
                FechaSimuladaActual = estado.FechaSimuladaActual,
                VelocidadMultiplicador = estado.VelocidadMultiplicador,
                UltimaEjecucionReal = estado.UltimaEjecucionReal,
                AutoGenerarFixtures = estado.AutoGenerarFixtures,
                AutoPublicarNoticias = estado.AutoPublicarNoticias,
                TotalPartidosSimulados = estado.TotalPartidosSimulados,
                TotalNoticiasGeneradas = estado.TotalNoticiasGeneradas,
                PartidosEnJuego = enJuego,
                PartidosProgramados = programados
            };
        }
    }
}
