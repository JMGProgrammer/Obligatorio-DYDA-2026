using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Reporteros.Api.Data;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Models;
using Reporteros.Api.Options;

namespace Reporteros.Api.Services
{
    public class FixtureGeneratorService : IFixtureGeneratorService
    {
        private readonly AppDbContext _db;
        private readonly SimulacionOptions _options;

        public FixtureGeneratorService(AppDbContext db, IOptions<SimulacionOptions> options)
        {
            _db = db;
            _options = options.Value;
        }

        public async Task<int> GenerarFixtureSiFaltaAsync(DateTime ahoraSimulado, CancellationToken ct = default)
        {
            var temporadasActivas = await _db.Temporadas
                .Include(t => t.Competicion)
                    .ThenInclude(c => c.Deporte)
                .Where(t => t.Estado == "en_curso")
                .ToListAsync(ct);

            var totalCreados = 0;
            foreach (var temporada in temporadasActivas)
            {
                var tieneFuturos = await _db.Partidos.AnyAsync(
                    p => p.TemporadaId == temporada.Id &&
                         p.FuenteId == _options.FuenteSimulacionId &&
                         p.Estado == "programado" &&
                         p.ProgramadoEn >= ahoraSimulado,
                    ct);

                if (!tieneFuturos)
                {
                    totalCreados += await GenerarFixtureTemporadaInternalAsync(temporada, ahoraSimulado, 2, ct);
                }
            }

            return totalCreados;
        }

        public async Task<int> GenerarFixtureTemporadaAsync(long temporadaId, DateTime desdeUtc, int cantidadFechas = 2, CancellationToken ct = default)
        {
            var temporada = await _db.Temporadas
                .Include(t => t.Competicion)
                    .ThenInclude(c => c.Deporte)
                .FirstOrDefaultAsync(t => t.Id == temporadaId, ct);

            if (temporada is null)
                return 0;

            return await GenerarFixtureTemporadaInternalAsync(temporada, desdeUtc, cantidadFechas, ct);
        }

        private async Task<int> GenerarFixtureTemporadaInternalAsync(
            Temporada temporada,
            DateTime desdeUtc,
            int cantidadFechas,
            CancellationToken ct)
        {
            var equiposIds = await _db.EquiposTemporada
                .Where(et => et.TemporadaId == temporada.Id)
                .OrderBy(et => et.EquipoId)
                .Select(et => et.EquipoId)
                .ToListAsync(ct);

            if (equiposIds.Count < 2)
                return 0;

            var deporteSlug = temporada.Competicion.Deporte.Slug;
            var regla = _options.ReglasPorDeporte.TryGetValue(deporteSlug, out var r)
                ? r
                : new ReglaDeporteOptions();

            var partidosExistentes = await _db.Partidos
                .CountAsync(p => p.TemporadaId == temporada.Id, ct);

            var rondas = GenerarRondasBerger(equiposIds);
            if (rondas.Count == 0)
                return 0;

            var partidosPorFecha = equiposIds.Count / 2;
            var rondaInicial = partidosPorFecha > 0 ? (partidosExistentes / partidosPorFecha) % rondas.Count : 0;

            var ultimoPartido = await _db.Partidos
                .Where(p => p.TemporadaId == temporada.Id)
                .OrderByDescending(p => p.ProgramadoEn)
                .Select(p => (DateTime?)p.ProgramadoEn)
                .FirstOrDefaultAsync(ct);

            var baseFechaUtc = ultimoPartido.HasValue && ultimoPartido.Value > desdeUtc
                ? ultimoPartido.Value.AddDays(regla.DiasEntreFechas)
                : desdeUtc.AddHours(6);

            var mejorDe = string.Equals(deporteSlug, "esports", StringComparison.OrdinalIgnoreCase) &&
                          !temporada.Competicion.Nombre.Contains("EA Sports", StringComparison.OrdinalIgnoreCase)
                ? 3
                : (int?)null;

            var creados = 0;
            for (var i = 0; i < Math.Max(1, cantidadFechas); i++)
            {
                var ronda = rondas[(rondaInicial + i) % rondas.Count];
                var fechaRondaBase = baseFechaUtc.AddDays(i * regla.DiasEntreFechas);
                var slots = GenerarSlotsParaRonda(fechaRondaBase, ronda.Count, regla);

                for (var idx = 0; idx < ronda.Count; idx++)
                {
                    var (localId, visitanteId) = ronda[idx];
                    var programadoEn = slots[idx];

                    if (programadoEn <= desdeUtc)
                        programadoEn = desdeUtc.AddHours(2 + idx);

                    var yaExiste = await _db.Partidos.AnyAsync(
                        p => p.TemporadaId == temporada.Id &&
                             p.Estado == "programado" &&
                             ((p.EquipoLocalId == localId && p.EquipoVisitanteId == visitanteId) ||
                              (p.EquipoLocalId == visitanteId && p.EquipoVisitanteId == localId)) &&
                             p.ProgramadoEn >= programadoEn.AddDays(-2) &&
                             p.ProgramadoEn <= programadoEn.AddDays(2),
                        ct);

                    if (yaExiste)
                        continue;

                    _db.Partidos.Add(new Partido
                    {
                        TemporadaId = temporada.Id,
                        EquipoLocalId = localId,
                        EquipoVisitanteId = visitanteId,
                        ProgramadoEn = DateTime.SpecifyKind(programadoEn, DateTimeKind.Utc),
                        FuenteId = _options.FuenteSimulacionId,
                        Estado = "programado",
                        MejorDe = mejorDe,
                        Version = 1,
                        ActualizadoEn = DateTime.SpecifyKind(desdeUtc, DateTimeKind.Utc)
                    });
                    creados++;
                }
            }

            if (creados > 0)
                await _db.SaveChangesAsync(ct);

            return creados;
        }

        public static List<List<(long LocalId, long VisitanteId)>> GenerarRondasBerger(IReadOnlyList<long> equipoIds)
        {
            var lista = equipoIds.ToList();
            if (lista.Count < 2)
                return new();

            if (lista.Count % 2 != 0)
                lista.Add(-1); // bye

            var n = lista.Count;
            var totalRondas = n - 1;
            var mitad = n / 2;
            var rondas = new List<List<(long, long)>>(totalRondas);

            var rotacion = new List<long>(lista);
            for (var ronda = 0; ronda < totalRondas; ronda++)
            {
                var cruces = new List<(long, long)>(mitad);
                for (var i = 0; i < mitad; i++)
                {
                    var a = rotacion[i];
                    var b = rotacion[n - 1 - i];
                    if (a == -1 || b == -1)
                        continue;

                    cruces.Add(ronda % 2 == 0 ? (a, b) : (b, a));
                }
                rondas.Add(cruces);

                var ultimo = rotacion[^1];
                rotacion.RemoveAt(n - 1);
                rotacion.Insert(1, ultimo);
            }

            return rondas;
        }

        private static List<DateTime> GenerarSlotsParaRonda(
            DateTime fechaBaseUtc,
            int cantidadPartidos,
            ReglaDeporteOptions regla)
        {
            var diasPermitidos = regla.DiasPermitidos.Count > 0
                ? regla.DiasPermitidos
                : new List<DayOfWeek> { DayOfWeek.Saturday, DayOfWeek.Sunday };

            var horarios = regla.HorariosUruguay.Count > 0
                ? regla.HorariosUruguay
                : new List<string> { "16:00", "19:30" };

            // Encontrar el primer día permitido a partir de fechaBaseUtc (en hora UY = UTC-3)
            var fechaUy = fechaBaseUtc.AddHours(-3).Date;
            var diasValidos = new List<DateTime>();
            for (var offset = 0; offset < 14 && diasValidos.Count < diasPermitidos.Count; offset++)
            {
                var candidato = fechaUy.AddDays(offset);
                if (diasPermitidos.Contains(candidato.DayOfWeek))
                    diasValidos.Add(candidato);
            }

            if (diasValidos.Count == 0)
                diasValidos.Add(fechaUy);

            var slots = new List<DateTime>(cantidadPartidos);
            for (var i = 0; i < cantidadPartidos; i++)
            {
                var dia = diasValidos[i % diasValidos.Count];
                var horaStr = horarios[(i / diasValidos.Count) % horarios.Count];
                var hora = TimeSpan.TryParse(horaStr, out var parsed) ? parsed : new TimeSpan(19, 30, 0);

                // Convertir hora UY (UTC-3) a UTC
                var utc = DateTime.SpecifyKind(dia.Add(hora).AddHours(3), DateTimeKind.Utc);
                slots.Add(utc);
            }

            return slots.OrderBy(s => s).ToList();
        }
    }
}
