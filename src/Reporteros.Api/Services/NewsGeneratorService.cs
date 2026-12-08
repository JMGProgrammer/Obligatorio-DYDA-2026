using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Reporteros.Api.Data;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Models;
using Reporteros.Api.Options;

namespace Reporteros.Api.Services
{
    public class NewsGeneratorService : INewsGeneratorService
    {
        private readonly AppDbContext _db;
        private readonly SimulacionOptions _options;

        public NewsGeneratorService(AppDbContext db, IOptions<SimulacionOptions> options)
        {
            _db = db;
            _options = options.Value;
        }

        public async Task<int> GenerarNoticiasParaTickAsync(
            DateTime ahoraSimulado,
            bool autoPublicar,
            IReadOnlyList<Partido> partidosFinalizadosRecientes,
            CancellationToken ct = default)
        {
            var generadas = 0;

            // 1. Crónicas post-partido (máximo 3 por tick para mantener ritmo editorial realista)
            foreach (var partido in partidosFinalizadosRecientes.Take(3))
            {
                if (await CrearCronicaPartidoAsync(partido, ahoraSimulado, autoPublicar, ct))
                    generadas++;
            }

            // 2. Previas de partidos próximos (dentro de las próximas 24 horas simuladas)
            var ventanaPrevia = ahoraSimulado.AddHours(24);
            var proximos = await _db.Partidos
                .Include(p => p.EquipoLocal)
                .Include(p => p.EquipoVisitante)
                .Include(p => p.Temporada)
                    .ThenInclude(t => t.Competicion)
                        .ThenInclude(c => c.Deporte)
                .Where(p => p.FuenteId == _options.FuenteSimulacionId && p.Estado == "programado" &&
                            p.ProgramadoEn > ahoraSimulado &&
                            p.ProgramadoEn <= ventanaPrevia)
                .OrderBy(p => p.ProgramadoEn)
                .Take(2)
                .ToListAsync(ct);

            foreach (var prox in proximos)
            {
                if (await CrearPreviaPartidoAsync(prox, ahoraSimulado, autoPublicar, ct))
                    generadas++;
            }

            if (generadas > 0)
                await _db.SaveChangesAsync(ct);

            return generadas;
        }

        private async Task<bool> CrearCronicaPartidoAsync(
            Partido partido,
            DateTime ahoraSimulado,
            bool autoPublicar,
            CancellationToken ct)
        {
            var cargado = await _db.Partidos
                .Include(p => p.EquipoLocal)
                .Include(p => p.EquipoVisitante)
                .Include(p => p.Eventos)
                .Include(p => p.Temporada)
                    .ThenInclude(t => t.Competicion)
                        .ThenInclude(c => c.Deporte)
                .FirstOrDefaultAsync(p => p.Id == partido.Id, ct);

            if (cargado is null)
                return false;

            var slug = TruncarSlug($"cronica-{cargado.EquipoLocal.Slug}-{cargado.EquipoVisitante.Slug}-{cargado.Id}");
            if (await _db.Articulos.AnyAsync(a => a.Slug == slug, ct))
                return false;

            var plantillas = _options.PlantillasCronica;
            if (plantillas.Count == 0)
                return false;

            var plantilla = plantillas[(int)(cargado.Id % plantillas.Count)];
            var ptsLocal = cargado.PuntosLocal ?? 0;
            var ptsVisit = cargado.PuntosVisitante ?? 0;

            var ganador = ptsLocal >= ptsVisit ? cargado.EquipoLocal.Nombre : cargado.EquipoVisitante.Nombre;
            var perdedor = ptsLocal >= ptsVisit ? cargado.EquipoVisitante.Nombre : cargado.EquipoLocal.Nombre;
            var mGanador = Math.Max(ptsLocal, ptsVisit);
            var mPerdedor = Math.Min(ptsLocal, ptsVisit);

            var resumenEventos = cargado.Eventos.Count > 0
                ? $"Se registraron {cargado.Eventos.Count} incidencias oficiales durante el encuentro."
                : "El trámite se mantuvo disputado de principio a fin.";

            var tokens = new Dictionary<string, string>
            {
                ["{Local}"] = cargado.EquipoLocal.Nombre,
                ["{Visitante}"] = cargado.EquipoVisitante.Nombre,
                ["{PuntosLocal}"] = ptsLocal.ToString(CultureInfo.InvariantCulture),
                ["{PuntosVisitante}"] = ptsVisit.ToString(CultureInfo.InvariantCulture),
                ["{Ganador}"] = ganador,
                ["{Perdedor}"] = perdedor,
                ["{MarcadorGanador}"] = mGanador.ToString(CultureInfo.InvariantCulture),
                ["{MarcadorPerdedor}"] = mPerdedor.ToString(CultureInfo.InvariantCulture),
                ["{Competicion}"] = cargado.Temporada.Competicion.Nombre,
                ["{Temporada}"] = cargado.Temporada.Etiqueta,
                ["{Deporte}"] = cargado.Temporada.Competicion.Deporte.Nombre,
                ["{ResumenEventos}"] = resumenEventos
            };

            var articulo = new Articulo
            {
                AutorUsuarioId = _options.AutorNoticiasUsuarioId,
                Slug = slug,
                Titulo = Truncar("Simulación: " + AplicarTokens(plantilla.Titulo, tokens), 200),
                Resumen = Truncar(AplicarTokens(plantilla.Resumen, tokens), 500),
                Cuerpo = AplicarTokens(plantilla.Cuerpo, tokens),
                Estado = autoPublicar ? "publicado" : "borrador",
                PublicadoEn = autoPublicar ? DateTime.SpecifyKind(ahoraSimulado, DateTimeKind.Utc) : null,
                ActualizadoEn = DateTime.SpecifyKind(ahoraSimulado, DateTimeKind.Utc),
                ArticulosDeporte = new List<ArticuloDeporte>
                {
                    new() { DeporteId = cargado.Temporada.Competicion.DeporteId }
                }
            };

            _db.Articulos.Add(articulo);
            return true;
        }

        private async Task<bool> CrearPreviaPartidoAsync(
            Partido partido,
            DateTime ahoraSimulado,
            bool autoPublicar,
            CancellationToken ct)
        {
            var slug = TruncarSlug($"previa-{partido.EquipoLocal.Slug}-{partido.EquipoVisitante.Slug}-{partido.Id}");
            if (await _db.Articulos.AnyAsync(a => a.Slug == slug, ct))
                return false;

            var plantillas = _options.PlantillasPrevia;
            if (plantillas.Count == 0)
                return false;

            var plantilla = plantillas[(int)(partido.Id % plantillas.Count)];
            var horaUy = partido.ProgramadoEn.AddHours(-3);

            var tokens = new Dictionary<string, string>
            {
                ["{Local}"] = partido.EquipoLocal.Nombre,
                ["{Visitante}"] = partido.EquipoVisitante.Nombre,
                ["{Competicion}"] = partido.Temporada.Competicion.Nombre,
                ["{Temporada}"] = partido.Temporada.Etiqueta,
                ["{Deporte}"] = partido.Temporada.Competicion.Deporte.Nombre,
                ["{FechaCorta}"] = horaUy.ToString("dd/MM", CultureInfo.InvariantCulture),
                ["{HoraUruguay}"] = horaUy.ToString("HH:mm", CultureInfo.InvariantCulture)
            };

            var articulo = new Articulo
            {
                AutorUsuarioId = _options.AutorNoticiasUsuarioId,
                Slug = slug,
                Titulo = Truncar("Simulación: " + AplicarTokens(plantilla.Titulo, tokens), 200),
                Resumen = Truncar(AplicarTokens(plantilla.Resumen, tokens), 500),
                Cuerpo = AplicarTokens(plantilla.Cuerpo, tokens),
                Estado = autoPublicar ? "publicado" : "borrador",
                PublicadoEn = autoPublicar ? DateTime.SpecifyKind(ahoraSimulado, DateTimeKind.Utc) : null,
                ActualizadoEn = DateTime.SpecifyKind(ahoraSimulado, DateTimeKind.Utc),
                ArticulosDeporte = new List<ArticuloDeporte>
                {
                    new() { DeporteId = partido.Temporada.Competicion.DeporteId }
                }
            };

            _db.Articulos.Add(articulo);
            return true;
        }

        private static string AplicarTokens(string texto, Dictionary<string, string> tokens)
        {
            var resultado = texto;
            foreach (var (k, v) in tokens)
                resultado = resultado.Replace(k, v, StringComparison.Ordinal);
            return resultado;
        }

        private static string Truncar(string texto, int max)
            => texto.Length <= max ? texto : texto[..max];

        private static string TruncarSlug(string slug)
        {
            var normalized = slug.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalized.Length);
            foreach (var ch in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                    continue;
                if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9') || ch == '-')
                    sb.Append(ch);
            }
            var clean = sb.ToString();
            return clean.Length <= 120 ? clean : clean[..120].TrimEnd('-');
        }
    }
}
