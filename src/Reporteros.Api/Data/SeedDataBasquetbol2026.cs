using Reporteros.Api.Models;

namespace Reporteros.Api.Data;

/// <summary>
/// Competiciones nacionales de básquetbol para la portada móvil.
/// LUB, LDA y DTA se modelan como competiciones independientes para que cada
/// una tenga su temporada, plantel, fixture y tabla propios.
/// </summary>
public static class SeedDataBasquetbol2026
{
    private static DateTime Fecha(int mes, int dia, int hora = 20)
        => new(2026, mes, dia, hora, 0, 0, DateTimeKind.Utc);

    public static readonly Competicion[] Competiciones =
    [
        new() { Id = 10, DeporteId = 2, Nombre = "Liga de Ascenso (LDA)", Ambito = "nacional", Formato = "liga" },
        new() { Id = 11, DeporteId = 2, Nombre = "Divisional Tercera de Ascenso (DTA)", Ambito = "nacional", Formato = "liga" }
    ];

    public static readonly Temporada[] Temporadas =
    [
        new() { Id = 14, CompeticionId = 10, Etiqueta = "2026", Inicio = Fecha(4, 1), Fin = Fecha(12, 20), Estado = "en_curso" },
        new() { Id = 15, CompeticionId = 11, Etiqueta = "2026", Inicio = Fecha(5, 1), Fin = Fecha(12, 20), Estado = "en_curso" }
    ];

    public static readonly Equipo[] Equipos =
    [
        new() { Id = 44, Nombre = "25 de Agosto", Slug = "25-de-agosto", Region = "Montevideo" },
        new() { Id = 45, Nombre = "Ateneo", Slug = "ateneo", Region = "Montevideo" },
        new() { Id = 46, Nombre = "Albatros", Slug = "albatros", Region = "Montevideo" },
        new() { Id = 47, Nombre = "Auriblanco", Slug = "auriblanco", Region = "Montevideo" },
        new() { Id = 48, Nombre = "Bohemios", Slug = "bohemios", Region = "Montevideo" },
        new() { Id = 49, Nombre = "Cader", Slug = "cader", Region = "Rocha" },
        new() { Id = 50, Nombre = "Capitol", Slug = "capitol", Region = "Montevideo" },
        new() { Id = 51, Nombre = "Capurro", Slug = "capurro", Region = "Montevideo" },
        new() { Id = 52, Nombre = "Colón", Slug = "colon-fc", Region = "Montevideo" },
        new() { Id = 53, Nombre = "Cordón", Slug = "cordon", Region = "Montevideo" },
        new() { Id = 54, Nombre = "Defensores de Maroñas", Slug = "defensores-de-maronas", Region = "Montevideo" },
        new() { Id = 55, Nombre = "Lagomar", Slug = "lagomar", Region = "Ciudad de la Costa" },
        new() { Id = 56, Nombre = "Larre Borges", Slug = "larreborges", Region = "Montevideo" },
        new() { Id = 57, Nombre = "Layva", Slug = "layva", Region = "Montevideo" },
        new() { Id = 58, Nombre = "Marne", Slug = "marne", Region = "Montevideo" },
        new() { Id = 59, Nombre = "Montevideo BBC", Slug = "montevideo-bbc", Region = "Montevideo" },
        new() { Id = 60, Nombre = "Olivol Mundial", Slug = "olivol-mundial", Region = "Montevideo" },
        new() { Id = 61, Nombre = "Reducto", Slug = "reducto", Region = "Montevideo" },
        new() { Id = 62, Nombre = "San Telmo Rápido Sport", Slug = "san-telmo", Region = "Montevideo" },
        new() { Id = 63, Nombre = "Stockolmo", Slug = "stockolmo", Region = "Montevideo" },
        new() { Id = 64, Nombre = "Tabaré", Slug = "tabare", Region = "Montevideo" },
        new() { Id = 65, Nombre = "Urupan", Slug = "urupan", Region = "Pando" },
        new() { Id = 66, Nombre = "Verdirrojo", Slug = "verdirrojo", Region = "Montevideo" },
        new() { Id = 67, Nombre = "Yale", Slug = "yale", Region = "Montevideo" }
    ];

    public static readonly EquipoTemporada[] EquiposTemporada =
    [
        // LDA: todos los clubes que compiten en la segunda línea y sus escudos locales.
        new() { Id = 91, TemporadaId = 14, EquipoId = 44 },
        new() { Id = 92, TemporadaId = 14, EquipoId = 45 },
        new() { Id = 93, TemporadaId = 14, EquipoId = 50 },
        new() { Id = 94, TemporadaId = 14, EquipoId = 51 },
        new() { Id = 95, TemporadaId = 14, EquipoId = 52 },
        new() { Id = 96, TemporadaId = 14, EquipoId = 53 },
        new() { Id = 97, TemporadaId = 14, EquipoId = 55 },
        new() { Id = 98, TemporadaId = 14, EquipoId = 43 },
        new() { Id = 99, TemporadaId = 14, EquipoId = 56 },
        new() { Id = 100, TemporadaId = 14, EquipoId = 20 },
        new() { Id = 101, TemporadaId = 14, EquipoId = 59 },
        new() { Id = 102, TemporadaId = 14, EquipoId = 63 },
        new() { Id = 103, TemporadaId = 14, EquipoId = 66 },
        new() { Id = 104, TemporadaId = 14, EquipoId = 67 },
        new() { Id = 105, TemporadaId = 14, EquipoId = 22 },
        new() { Id = 106, TemporadaId = 14, EquipoId = 40 },

        // DTA: tercera categoría, con clubes históricos y los escudos disponibles.
        new() { Id = 107, TemporadaId = 15, EquipoId = 46 },
        new() { Id = 108, TemporadaId = 15, EquipoId = 47 },
        new() { Id = 109, TemporadaId = 15, EquipoId = 48 },
        new() { Id = 110, TemporadaId = 15, EquipoId = 42 },
        new() { Id = 111, TemporadaId = 15, EquipoId = 49 },
        new() { Id = 112, TemporadaId = 15, EquipoId = 54 },
        new() { Id = 113, TemporadaId = 15, EquipoId = 57 },
        new() { Id = 114, TemporadaId = 15, EquipoId = 58 },
        new() { Id = 115, TemporadaId = 15, EquipoId = 60 },
        new() { Id = 116, TemporadaId = 15, EquipoId = 61 },
        new() { Id = 117, TemporadaId = 15, EquipoId = 62 },
        new() { Id = 118, TemporadaId = 15, EquipoId = 64 },
        new() { Id = 119, TemporadaId = 15, EquipoId = 65 },
        new() { Id = 120, TemporadaId = 15, EquipoId = 67 }
    ];

    public static readonly Partido[] Partidos =
    [
        // Partidos jugados para que las tablas tengan una lectura inicial útil.
        new() { Id = 55, TemporadaId = 14, EquipoLocalId = 44, EquipoVisitanteId = 53, ProgramadoEn = Fecha(8, 12), Estado = "finalizado", PuntosLocal = 82, PuntosVisitante = 74, Version = 1, ActualizadoEn = Fecha(8, 12, 22) },
        new() { Id = 56, TemporadaId = 14, EquipoLocalId = 43, EquipoVisitanteId = 20, ProgramadoEn = Fecha(8, 19), Estado = "finalizado", PuntosLocal = 77, PuntosVisitante = 80, Version = 1, ActualizadoEn = Fecha(8, 19, 22) },
        new() { Id = 57, TemporadaId = 15, EquipoLocalId = 46, EquipoVisitanteId = 48, ProgramadoEn = Fecha(8, 14), Estado = "finalizado", PuntosLocal = 69, PuntosVisitante = 61, Version = 1, ActualizadoEn = Fecha(8, 14, 22) },
        new() { Id = 58, TemporadaId = 15, EquipoLocalId = 42, EquipoVisitanteId = 64, ProgramadoEn = Fecha(8, 21), Estado = "finalizado", PuntosLocal = 72, PuntosVisitante = 76, Version = 1, ActualizadoEn = Fecha(8, 21, 22) },

        // Próximos encuentros: la portada muestra como máximo dos por torneo.
        new() { Id = 59, TemporadaId = 14, EquipoLocalId = 50, EquipoVisitanteId = 55, ProgramadoEn = Fecha(9, 18), Estado = "programado", Version = 1, ActualizadoEn = Fecha(9, 1, 10) },
        new() { Id = 60, TemporadaId = 14, EquipoLocalId = 56, EquipoVisitanteId = 66, ProgramadoEn = Fecha(9, 25), Estado = "programado", Version = 1, ActualizadoEn = Fecha(9, 1, 10) },
        new() { Id = 61, TemporadaId = 15, EquipoLocalId = 47, EquipoVisitanteId = 60, ProgramadoEn = Fecha(9, 19), Estado = "programado", Version = 1, ActualizadoEn = Fecha(9, 1, 10) },
        new() { Id = 62, TemporadaId = 15, EquipoLocalId = 61, EquipoVisitanteId = 65, ProgramadoEn = Fecha(9, 26), Estado = "programado", Version = 1, ActualizadoEn = Fecha(9, 1, 10) }
    ];
}
