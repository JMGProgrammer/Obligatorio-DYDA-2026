using Reporteros.Api.Models;

namespace Reporteros.Api.Data;

/// <summary>
/// Juego de datos de prueba ampliado: fútbol, básquetbol y esports con varias
/// temporadas, planteles, resultados en todos los estados, eventos, auditoría
/// y crónicas. Se suma al seed original; usa IDs nuevos para que la migración
/// resultante solo inserte filas y no modifique las ya aplicadas.
/// </summary>
public static class SeedDataAmpliado
{
    private static DateTime Fecha(int anio, int mes, int dia, int hora = 12, int minuto = 0)
        => new(anio, mes, dia, hora, minuto, 0, DateTimeKind.Utc);

    public static readonly Juego[] Juegos =
    [
        new() { Id = 2, Slug = "counter-strike-2", Nombre = "Counter-Strike 2", DeporteId = 3 },
        new() { Id = 3, Slug = "ea-sports-fc", Nombre = "EA Sports FC", DeporteId = 3 },
        new() { Id = 4, Slug = "valorant", Nombre = "Valorant", DeporteId = 3 }
    ];

    public static readonly Fuente[] Fuentes =
    [
        new() { Id = 3, Titulo = "Acta oficial LUB", Url = "https://www.lub.org.uy", Confianza = "alta", Atribucion = "LUB", CapturadoEn = Fecha(2026, 11, 1) },
        new() { Id = 4, Titulo = "Registro esports AUDV", Url = "https://audv.org.uy", Confianza = "media", Atribucion = "AUDV", CapturadoEn = Fecha(2026, 11, 1) },
        new() { Id = 5, Titulo = "Cobertura editorial REPORTEROS", Url = "https://reporteros.uy", Confianza = "media", Atribucion = "Redacción REPORTEROS", CapturadoEn = Fecha(2026, 11, 20) }
    ];

    public static readonly Usuario[] Usuarios =
    [
        new() { Id = 5, Correo = "redactor@reporteros.uy", NombreMostrado = "Redactor", Rol = "editor", PasswordHash = "AQAAAAEAACcQAAAAEPFtpYysK++ZyMuQ4lXZGumfPzGNLmx7Rn08JNT8JuT/mj8xjDBo5jgxqN3LjVobpw==" },
        new() { Id = 6, Correo = "corrector@reporteros.uy", NombreMostrado = "Corrector", Rol = "revisor", PasswordHash = "AQAAAAEAACcQAAAAEPFtpYysK++ZyMuQ4lXZGumfPzGNLmx7Rn08JNT8JuT/mj8xjDBo5jgxqN3LjVobpw==" }
    ];

    public static readonly Competicion[] Competiciones =
    [
        new() { Id = 4, DeporteId = 1, Nombre = "Copa AUF Uruguay", Ambito = "nacional", Formato = "copa" },
        new() { Id = 5, DeporteId = 1, Nombre = "Supercopa Uruguaya", Ambito = "nacional", Formato = "copa" },
        new() { Id = 6, DeporteId = 2, Nombre = "Copa Uruguaya de Básquetbol", Ambito = "nacional", Formato = "copa" },
        new() { Id = 7, DeporteId = 3, JuegoId = 3, Nombre = "eLiga FUFV", Ambito = "nacional", Formato = "liga", UrlLogo = "/assets/competitions/eliga-fufv/eliga-fufv-logo.webp", SourceUrl = "https://audv.uy/tournaments", SourceStatus = "listado", EditorialStatus = "unconfirmed", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 8, DeporteId = 3, JuegoId = 3, Nombre = "SuperLiga FUFV", Ambito = "nacional", Formato = "liga", UrlLogo = "/assets/competitions/superliga-fufv/superliga-fufv-logo.webp", SourceUrl = "https://audv.uy/tournaments", SourceStatus = "listado", EditorialStatus = "unconfirmed", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 9, DeporteId = 3, JuegoId = 3, Nombre = "Copa Uruguay FUFV", Ambito = "nacional", Formato = "copa", UrlLogo = "/assets/competitions/copa-uy-fufv/copa-uy-fufv-logo.png", SourceUrl = "https://audv.uy/tournaments", SourceStatus = "listado", EditorialStatus = "unconfirmed", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 20, DeporteId = 3, JuegoId = 1, Nombre = "Liga Uruguaya de League of Legends", Ambito = "nacional", Formato = "liga", UrlLogo = "/assets/competitions/lpu/lpu-logo.png", SourceUrl = "https://audv.uy/tournaments", SourceStatus = "listado", EditorialStatus = "unconfirmed", LastVerifiedAt = Fecha(2026, 12, 13) }
    ];

    public static readonly Temporada[] Temporadas =
    [
        new() { Id = 4, CompeticionId = 1, Etiqueta = "2025", Inicio = Fecha(2025, 3, 1), Fin = Fecha(2025, 11, 30), Estado = "finalizada" },
        new() { Id = 5, CompeticionId = 4, Etiqueta = "2026", Inicio = Fecha(2026, 6, 1), Fin = Fecha(2026, 11, 30), Estado = "en_curso" },
        new() { Id = 6, CompeticionId = 5, Etiqueta = "2026", Inicio = Fecha(2026, 1, 20), Fin = Fecha(2026, 2, 15), Estado = "finalizada" },
        new() { Id = 7, CompeticionId = 2, Etiqueta = "2025", Inicio = Fecha(2025, 4, 1), Fin = Fecha(2025, 12, 15), Estado = "finalizada" },
        new() { Id = 8, CompeticionId = 6, Etiqueta = "2026", Inicio = Fecha(2026, 7, 1), Fin = Fecha(2026, 11, 30), Estado = "en_curso" },
        new() { Id = 9, CompeticionId = 3, Etiqueta = "2025 Split 2", Inicio = Fecha(2025, 8, 1), Fin = Fecha(2025, 12, 20), Estado = "finalizada" },
        new() { Id = 10, CompeticionId = 3, Etiqueta = "2026 Split 2", Inicio = Fecha(2026, 9, 1), Fin = Fecha(2026, 12, 20), Estado = "en_curso" },
        new() { Id = 11, CompeticionId = 7, Etiqueta = "eLiga FUFV T32 - Apertura", SeasonCode = "T32", Inicio = Fecha(2026, 3, 1), Fin = Fecha(2026, 12, 15), Estado = "historical", SourceStatus = "listado", EditorialStatus = "unconfirmed", SourceUrl = "https://audv.uy/tournaments", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 12, CompeticionId = 7, Etiqueta = "eLiga FUFV T32 - Clausura", SeasonCode = "T32", Inicio = Fecha(2026, 5, 1), Fin = Fecha(2026, 10, 31), Estado = "historical", SourceStatus = "listado", EditorialStatus = "unconfirmed", SourceUrl = "https://audv.uy/tournaments", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 13, CompeticionId = 7, Etiqueta = "eLiga FUFV T31 - Apertura", SeasonCode = "T31", Inicio = Fecha(2026, 4, 1), Fin = Fecha(2026, 11, 30), Estado = "historical", SourceStatus = "listado", EditorialStatus = "unconfirmed", SourceUrl = "https://audv.uy/tournaments", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 20, CompeticionId = 7, Etiqueta = "eLiga FUFV T31 - Clausura", SeasonCode = "T31", Inicio = Fecha(2026, 8, 1), Fin = Fecha(2026, 12, 20), Estado = "historical", SourceStatus = "listado", EditorialStatus = "unconfirmed", SourceUrl = "https://audv.uy/tournaments", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 21, CompeticionId = 9, Etiqueta = "Copa Uruguay FUFV T30 - Grupo A", SeasonCode = "T30", Inicio = Fecha(2026, 7, 1), Fin = Fecha(2026, 11, 30), Estado = "historical", SourceStatus = "listado", EditorialStatus = "unconfirmed", SourceUrl = "https://audv.uy/tournaments/68", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 22, CompeticionId = 8, Etiqueta = "SuperLiga FUFV - Edición histórica", SeasonCode = null, Inicio = Fecha(2026, 3, 1), Fin = Fecha(2026, 12, 15), Estado = "historical", SourceStatus = "listado", EditorialStatus = "unconfirmed", SourceUrl = "https://audv.uy/tournaments", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 23, CompeticionId = 20, Etiqueta = "LPU Season 1", SeasonCode = null, Inicio = Fecha(2026, 10, 1), Fin = Fecha(2026, 12, 15), Estado = "historical", SourceStatus = "listado", EditorialStatus = "unconfirmed", SourceUrl = "https://blog.audv.uy/2022/10/penarol-campeon-en-la-season-1-lpu-league-of-legends/", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 24, CompeticionId = 20, Etiqueta = "LPU Season 2", SeasonCode = null, Inicio = Fecha(2026, 2, 1), Fin = Fecha(2026, 5, 15), Estado = "historical", SourceStatus = "listado", EditorialStatus = "unconfirmed", SourceUrl = "https://blog.audv.uy/2023/02/final-presencial-lpu-en-lifecinemas/", LastVerifiedAt = Fecha(2026, 12, 13) },
        new() { Id = 25, CompeticionId = 20, Etiqueta = "LPU T-7", SeasonCode = "T-7", Inicio = Fecha(2026, 6, 28), Fin = Fecha(2026, 12, 31), Estado = "historical", SourceStatus = "listado", EditorialStatus = "unconfirmed", SourceUrl = "https://audv.uy/tournaments/80", LastVerifiedAt = Fecha(2026, 12, 13) }
    ];

    public static readonly Equipo[] Equipos =
    [
        new() { Id = 9, Nombre = "Cerro Largo", Slug = "cerro-largo", Region = "Melo" },
        new() { Id = 10, Nombre = "Plaza Colonia", Slug = "plaza-colonia", Region = "Colonia" },
        new() { Id = 11, Nombre = "Boston River", Slug = "boston-river", Region = "Montevideo" },
        new() { Id = 12, Nombre = "Racing", Slug = "racing", Region = "Montevideo" },
        new() { Id = 13, Nombre = "Wanderers", Slug = "wanderers", Region = "Montevideo" },
        new() { Id = 14, Nombre = "Danubio", Slug = "danubio", Region = "Montevideo" },
        new() { Id = 16, Nombre = "Progreso", Slug = "progreso", Region = "Montevideo" },
        new() { Id = 17, Nombre = "Nacional Básquetbol", Slug = "nacional-basquetbol", Region = "Montevideo" },
        new() { Id = 18, Nombre = "Peñarol Básquetbol", Slug = "penarol-basquetbol", Region = "Montevideo" },
        new() { Id = 19, Nombre = "Olimpia", Slug = "olimpia", Region = "Montevideo" },
        new() { Id = 20, Nombre = "Sayago", Slug = "sayago", Region = "Montevideo" },
        new() { Id = 21, Nombre = "Trouville", Slug = "trouville", Region = "Montevideo" },
        new() { Id = 22, Nombre = "Welcome", Slug = "welcome", Region = "Montevideo" },
        new() { Id = 23, Nombre = "Nacional eSports", Slug = "nacional-esports", Region = "Montevideo" },
        new() { Id = 24, Nombre = "Peñarol eSports", Slug = "penarol-esports", Region = "Montevideo" },
        new() { Id = 25, Nombre = "Racing eSports", Slug = "racing-esports", Region = "Montevideo" },
        new() { Id = 26, Nombre = "River Plate eSports", Slug = "river-plate-esports", Region = "Montevideo" },
        new() { Id = 27, Nombre = "Defensor Sporting eSports", Slug = "defensor-sporting-esports", Region = "Montevideo" },
        new() { Id = 28, Nombre = "Cerrito eSports", Slug = "cerrito-esports", Region = "Montevideo" },
        new() { Id = 29, Nombre = "Villa Española eSports", Slug = "villa-espanola-esports", Region = "Montevideo" },
        new() { Id = 30, Nombre = "Danubio eSports", Slug = "danubio-esports", Region = "Montevideo" },
        new() { Id = 101, Nombre = "Boston River eSports", Slug = "boston-river-esports", Region = "Montevideo" },
        new() { Id = 102, Nombre = "De Rebote eSports", Slug = "de-rebote-esports", Region = "Montevideo" },
        new() { Id = 103, Nombre = "Treinta y Tres eSports", Slug = "treinta-y-tres-esports", Region = "Treinta y Tres" },
        new() { Id = 104, Nombre = "PDA esports EAFC", Slug = "pda-esports-eafc", Region = "Montevideo" },
        new() { Id = 105, Nombre = "Sportivo Bella Italia eSports", Slug = "sportivo-bella-italia-esports", Region = "Montevideo" },
        new() { Id = 106, Nombre = "Souls Esports", Slug = "souls-esports", Region = "Montevideo" },
        new() { Id = 107, Nombre = "Snake Eaters eSports", Slug = "snake-eaters-esports", Region = "Montevideo" },
        new() { Id = 108, Nombre = "Lynx Gaming eSports", Slug = "lynx-gaming-esports", Region = "Montevideo" },
        new() { Id = 109, Nombre = "Team Evermeet eSports", Slug = "team-evermeet-esports", Region = "Montevideo" },
        new() { Id = 110, Nombre = "Saihun eSports", Slug = "saihun-esports", Region = "Montevideo" },
        new() { Id = 111, Nombre = "Ursus eSports", Slug = "ursus-esports", Region = "Montevideo" }
    ];

    public static readonly EquipoTemporada[] EquiposTemporada =
    [
        // Temporada 1 - Campeonato Uruguayo 2026
        new() { Id = 9, TemporadaId = 1, EquipoId = 9 },
        new() { Id = 10, TemporadaId = 1, EquipoId = 10 },
        new() { Id = 11, TemporadaId = 1, EquipoId = 11 },
        new() { Id = 12, TemporadaId = 1, EquipoId = 12 },
        new() { Id = 13, TemporadaId = 1, EquipoId = 13 },
        new() { Id = 14, TemporadaId = 1, EquipoId = 14 },
        new() { Id = 16, TemporadaId = 1, EquipoId = 16 },
        // Temporada 2 - LUB 2026
        new() { Id = 17, TemporadaId = 2, EquipoId = 17 },
        new() { Id = 18, TemporadaId = 2, EquipoId = 18 },
        new() { Id = 19, TemporadaId = 2, EquipoId = 19 },
        new() { Id = 20, TemporadaId = 2, EquipoId = 20 },
        new() { Id = 21, TemporadaId = 2, EquipoId = 21 },
        new() { Id = 22, TemporadaId = 2, EquipoId = 22 },
        // Temporada 3 - LoL 2026 Split 1
        new() { Id = 23, TemporadaId = 3, EquipoId = 23 },
        new() { Id = 24, TemporadaId = 3, EquipoId = 24 },
        new() { Id = 25, TemporadaId = 3, EquipoId = 25 },
        new() { Id = 26, TemporadaId = 3, EquipoId = 26 },
        new() { Id = 191, TemporadaId = 3, EquipoId = 27 },
        new() { Id = 192, TemporadaId = 3, EquipoId = 28 },
        // Temporada 4 - Campeonato Uruguayo 2025
        new() { Id = 27, TemporadaId = 4, EquipoId = 1 },
        new() { Id = 28, TemporadaId = 4, EquipoId = 2 },
        new() { Id = 29, TemporadaId = 4, EquipoId = 3 },
        new() { Id = 30, TemporadaId = 4, EquipoId = 4 },
        new() { Id = 31, TemporadaId = 4, EquipoId = 9 },
        new() { Id = 32, TemporadaId = 4, EquipoId = 10 },
        // Temporada 5 - Copa AUF 2026
        new() { Id = 33, TemporadaId = 5, EquipoId = 1 },
        new() { Id = 34, TemporadaId = 5, EquipoId = 2 },
        new() { Id = 35, TemporadaId = 5, EquipoId = 3 },
        new() { Id = 36, TemporadaId = 5, EquipoId = 13 },
        new() { Id = 37, TemporadaId = 5, EquipoId = 14 },
        new() { Id = 38, TemporadaId = 5, EquipoId = 16 },
        // Temporada 6 - Supercopa 2026
        new() { Id = 39, TemporadaId = 6, EquipoId = 1 },
        new() { Id = 40, TemporadaId = 6, EquipoId = 2 },
        // Temporada 7 - LUB 2025
        new() { Id = 41, TemporadaId = 7, EquipoId = 5 },
        new() { Id = 42, TemporadaId = 7, EquipoId = 6 },
        new() { Id = 43, TemporadaId = 7, EquipoId = 17 },
        new() { Id = 44, TemporadaId = 7, EquipoId = 18 },
        // Temporada 8 - Copa Básquetbol 2026
        new() { Id = 45, TemporadaId = 8, EquipoId = 5 },
        new() { Id = 46, TemporadaId = 8, EquipoId = 6 },
        new() { Id = 47, TemporadaId = 8, EquipoId = 19 },
        new() { Id = 48, TemporadaId = 8, EquipoId = 20 },
        new() { Id = 49, TemporadaId = 8, EquipoId = 21 },
        new() { Id = 50, TemporadaId = 8, EquipoId = 22 },
        // Temporada 9 - LoL 2025 Split 2
        new() { Id = 51, TemporadaId = 9, EquipoId = 23 },
        new() { Id = 52, TemporadaId = 9, EquipoId = 24 },
        new() { Id = 53, TemporadaId = 9, EquipoId = 25 },
        new() { Id = 54, TemporadaId = 9, EquipoId = 26 },
        // Temporada 10 - LoL 2026 Split 2
        new() { Id = 55, TemporadaId = 10, EquipoId = 23 },
        new() { Id = 56, TemporadaId = 10, EquipoId = 24 },
        new() { Id = 57, TemporadaId = 10, EquipoId = 25 },
        new() { Id = 58, TemporadaId = 10, EquipoId = 26 },
        new() { Id = 59, TemporadaId = 10, EquipoId = 27 },
        new() { Id = 60, TemporadaId = 10, EquipoId = 28 },
        // Temporada 11 - CS2 2026
        new() { Id = 61, TemporadaId = 11, EquipoId = 23 },
        new() { Id = 62, TemporadaId = 11, EquipoId = 24 },
        new() { Id = 63, TemporadaId = 11, EquipoId = 25 },
        new() { Id = 64, TemporadaId = 11, EquipoId = 26 },
        new() { Id = 65, TemporadaId = 11, EquipoId = 27 },
        new() { Id = 66, TemporadaId = 11, EquipoId = 28 },
        // Temporada 12 - EA Sports FC 2026
        new() { Id = 67, TemporadaId = 12, EquipoId = 29 },
        new() { Id = 68, TemporadaId = 12, EquipoId = 30 },
        new() { Id = 69, TemporadaId = 12, EquipoId = 101 },
        new() { Id = 70, TemporadaId = 12, EquipoId = 102 },
        // Temporada 13 - Valorant 2026
        new() { Id = 71, TemporadaId = 13, EquipoId = 23 },
        new() { Id = 72, TemporadaId = 13, EquipoId = 24 },
        new() { Id = 73, TemporadaId = 13, EquipoId = 27 },
        new() { Id = 74, TemporadaId = 13, EquipoId = 28 },
        new() { Id = 75, TemporadaId = 13, EquipoId = 29 },
        new() { Id = 76, TemporadaId = 13, EquipoId = 30 }
    ];

    public static readonly Partido[] Partidos =
    [
        // Campeonato Uruguayo 2026
        new() { Id = 10, TemporadaId = 1, EquipoLocalId = 9, EquipoVisitanteId = 10, ProgramadoEn = Fecha(2026, 8, 13, 20), Estado = "finalizado", PuntosLocal = 1, PuntosVisitante = 0, Version = 1, FuenteId = 1, PublicadoEn = Fecha(2026, 8, 13, 22), ActualizadoEn = Fecha(2026, 8, 13, 22) },
        new() { Id = 11, TemporadaId = 1, EquipoLocalId = 11, EquipoVisitanteId = 12, ProgramadoEn = Fecha(2026, 8, 14, 19), Estado = "finalizado", PuntosLocal = 2, PuntosVisitante = 2, Version = 1, FuenteId = 1, PublicadoEn = Fecha(2026, 8, 14, 21), ActualizadoEn = Fecha(2026, 8, 14, 21) },
        new() { Id = 12, TemporadaId = 1, EquipoLocalId = 13, EquipoVisitanteId = 14, ProgramadoEn = Fecha(2026, 8, 15, 16), Estado = "finalizado", PuntosLocal = 0, PuntosVisitante = 1, Version = 1, FuenteId = 1, PublicadoEn = Fecha(2026, 8, 15, 18), ActualizadoEn = Fecha(2026, 8, 15, 18) },
        new() { Id = 14, TemporadaId = 1, EquipoLocalId = 9, EquipoVisitanteId = 3, ProgramadoEn = Fecha(2026, 9, 24, 20), Estado = "programado", Version = 1, ActualizadoEn = Fecha(2026, 8, 20, 10) },
        new() { Id = 15, TemporadaId = 1, EquipoLocalId = 10, EquipoVisitanteId = 4, ProgramadoEn = Fecha(2026, 9, 25, 17), Estado = "programado", Version = 1, ActualizadoEn = Fecha(2026, 8, 20, 10) },
        new() { Id = 16, TemporadaId = 1, EquipoLocalId = 11, EquipoVisitanteId = 13, ProgramadoEn = Fecha(2026, 9, 26, 19), Estado = "suspendido", Version = 1, ActualizadoEn = Fecha(2026, 9, 26, 20) },
        new() { Id = 17, TemporadaId = 1, EquipoLocalId = 12, EquipoVisitanteId = 14, ProgramadoEn = Fecha(2026, 10, 1, 20), Estado = "provisional", PuntosLocal = 1, PuntosVisitante = 1, Version = 1, FuenteId = 2, ActualizadoEn = Fecha(2026, 10, 1, 22) },
        // LUB 2026
        new() { Id = 18, TemporadaId = 2, EquipoLocalId = 17, EquipoVisitanteId = 18, ProgramadoEn = Fecha(2026, 9, 6, 21), Estado = "finalizado", PuntosLocal = 92, PuntosVisitante = 88, Version = 1, FuenteId = 3, PublicadoEn = Fecha(2026, 9, 6, 23), ActualizadoEn = Fecha(2026, 9, 6, 23) },
        new() { Id = 19, TemporadaId = 2, EquipoLocalId = 19, EquipoVisitanteId = 20, ProgramadoEn = Fecha(2026, 9, 13, 20), Estado = "finalizado", PuntosLocal = 76, PuntosVisitante = 81, Version = 1, FuenteId = 3, PublicadoEn = Fecha(2026, 9, 13, 22), ActualizadoEn = Fecha(2026, 9, 13, 22) },
        new() { Id = 20, TemporadaId = 2, EquipoLocalId = 21, EquipoVisitanteId = 22, ProgramadoEn = Fecha(2026, 9, 19, 21), Estado = "publicado", PuntosLocal = 95, PuntosVisitante = 90, Version = 1, FuenteId = 3, PublicadoEn = Fecha(2026, 9, 19, 23), ActualizadoEn = Fecha(2026, 9, 19, 23) },
        new() { Id = 21, TemporadaId = 2, EquipoLocalId = 5, EquipoVisitanteId = 17, ProgramadoEn = Fecha(2026, 10, 3, 21), Estado = "programado", Version = 1, ActualizadoEn = Fecha(2026, 9, 1, 10) },
        new() { Id = 22, TemporadaId = 2, EquipoLocalId = 6, EquipoVisitanteId = 19, ProgramadoEn = Fecha(2026, 10, 4, 19), Estado = "programado", Version = 1, ActualizadoEn = Fecha(2026, 9, 1, 10) },
        // LoL 2026 Split 1
        new() { Id = 23, TemporadaId = 3, EquipoLocalId = 23, EquipoVisitanteId = 24, ProgramadoEn = Fecha(2026, 6, 24, 18), Estado = "finalizado", PuntosLocal = 2, PuntosVisitante = 1, MejorDe = 3, Version = 1, FuenteId = 4, PublicadoEn = Fecha(2026, 6, 24, 21), ActualizadoEn = Fecha(2026, 6, 24, 21) },
        new() { Id = 24, TemporadaId = 3, EquipoLocalId = 25, EquipoVisitanteId = 26, ProgramadoEn = Fecha(2026, 7, 1, 18), Estado = "finalizado", PuntosLocal = 0, PuntosVisitante = 2, MejorDe = 3, Version = 1, FuenteId = 4, PublicadoEn = Fecha(2026, 7, 1, 21), ActualizadoEn = Fecha(2026, 7, 1, 21) },
        new() { Id = 25, TemporadaId = 3, EquipoLocalId = 27, EquipoVisitanteId = 28, ProgramadoEn = Fecha(2026, 7, 8, 18), Estado = "publicado", PuntosLocal = 2, PuntosVisitante = 0, MejorDe = 3, Version = 1, FuenteId = 4, PublicadoEn = Fecha(2026, 7, 8, 21), ActualizadoEn = Fecha(2026, 7, 8, 21) },
        new() { Id = 26, TemporadaId = 3, EquipoLocalId = 29, EquipoVisitanteId = 30, ProgramadoEn = Fecha(2026, 7, 15, 18), Estado = "programado", MejorDe = 3, Version = 1, ActualizadoEn = Fecha(2026, 6, 20, 10) },
        // Campeonato Uruguayo 2025
        new() { Id = 27, TemporadaId = 4, EquipoLocalId = 1, EquipoVisitanteId = 2, ProgramadoEn = Fecha(2025, 9, 14, 20), Estado = "finalizado", PuntosLocal = 2, PuntosVisitante = 1, Version = 1, FuenteId = 1, PublicadoEn = Fecha(2025, 9, 14, 22), ActualizadoEn = Fecha(2025, 9, 14, 22) },
        new() { Id = 28, TemporadaId = 4, EquipoLocalId = 3, EquipoVisitanteId = 4, ProgramadoEn = Fecha(2025, 9, 21, 19), Estado = "finalizado", PuntosLocal = 1, PuntosVisitante = 1, Version = 1, FuenteId = 1, PublicadoEn = Fecha(2025, 9, 21, 21), ActualizadoEn = Fecha(2025, 9, 21, 21) },
        new() { Id = 29, TemporadaId = 4, EquipoLocalId = 9, EquipoVisitanteId = 10, ProgramadoEn = Fecha(2025, 10, 5, 17), Estado = "finalizado", PuntosLocal = 0, PuntosVisitante = 2, Version = 1, FuenteId = 1, PublicadoEn = Fecha(2025, 10, 5, 19), ActualizadoEn = Fecha(2025, 10, 5, 19) },
        new() { Id = 30, TemporadaId = 4, EquipoLocalId = 1, EquipoVisitanteId = 9, ProgramadoEn = Fecha(2025, 11, 9, 20), Estado = "programado", Version = 1, ActualizadoEn = Fecha(2025, 10, 1, 10) },
        // Copa AUF 2026
        new() { Id = 31, TemporadaId = 5, EquipoLocalId = 1, EquipoVisitanteId = 13, ProgramadoEn = Fecha(2026, 8, 2, 20), Estado = "finalizado", PuntosLocal = 3, PuntosVisitante = 0, Version = 1, FuenteId = 1, PublicadoEn = Fecha(2026, 8, 2, 22), ActualizadoEn = Fecha(2026, 8, 2, 22) },
        new() { Id = 32, TemporadaId = 5, EquipoLocalId = 2, EquipoVisitanteId = 14, ProgramadoEn = Fecha(2026, 8, 9, 19), Estado = "finalizado", PuntosLocal = 1, PuntosVisitante = 2, Version = 1, FuenteId = 1, PublicadoEn = Fecha(2026, 8, 9, 21), ActualizadoEn = Fecha(2026, 8, 9, 21) },
        new() { Id = 33, TemporadaId = 5, EquipoLocalId = 3, EquipoVisitanteId = 16, ProgramadoEn = Fecha(2026, 8, 30, 18), Estado = "programado", Version = 1, ActualizadoEn = Fecha(2026, 8, 1, 10) },
        // Supercopa 2026
        new() { Id = 34, TemporadaId = 6, EquipoLocalId = 1, EquipoVisitanteId = 2, ProgramadoEn = Fecha(2026, 1, 27, 20), Estado = "finalizado", PuntosLocal = 1, PuntosVisitante = 1, Version = 1, FuenteId = 1, PublicadoEn = Fecha(2026, 1, 27, 22), ActualizadoEn = Fecha(2026, 1, 27, 22) },
        new() { Id = 35, TemporadaId = 6, EquipoLocalId = 2, EquipoVisitanteId = 1, ProgramadoEn = Fecha(2026, 2, 3, 20), Estado = "finalizado", PuntosLocal = 0, PuntosVisitante = 2, Version = 1, FuenteId = 1, PublicadoEn = Fecha(2026, 2, 3, 22), ActualizadoEn = Fecha(2026, 2, 3, 22) },
        // LUB 2025
        new() { Id = 36, TemporadaId = 7, EquipoLocalId = 5, EquipoVisitanteId = 17, ProgramadoEn = Fecha(2025, 10, 11, 21), Estado = "finalizado", PuntosLocal = 88, PuntosVisitante = 79, Version = 1, FuenteId = 3, PublicadoEn = Fecha(2025, 10, 11, 23), ActualizadoEn = Fecha(2025, 10, 11, 23) },
        new() { Id = 37, TemporadaId = 7, EquipoLocalId = 6, EquipoVisitanteId = 18, ProgramadoEn = Fecha(2025, 10, 18, 20), Estado = "finalizado", PuntosLocal = 91, PuntosVisitante = 85, Version = 1, FuenteId = 3, PublicadoEn = Fecha(2025, 10, 18, 22), ActualizadoEn = Fecha(2025, 10, 18, 22) },
        new() { Id = 38, TemporadaId = 7, EquipoLocalId = 17, EquipoVisitanteId = 18, ProgramadoEn = Fecha(2025, 11, 22, 21), Estado = "finalizado", PuntosLocal = 77, PuntosVisitante = 80, Version = 1, FuenteId = 3, PublicadoEn = Fecha(2025, 11, 22, 23), ActualizadoEn = Fecha(2025, 11, 22, 23) },
        // Copa Básquetbol 2026
        new() { Id = 39, TemporadaId = 8, EquipoLocalId = 5, EquipoVisitanteId = 19, ProgramadoEn = Fecha(2026, 8, 16, 20), Estado = "finalizado", PuntosLocal = 84, PuntosVisitante = 78, Version = 1, FuenteId = 3, PublicadoEn = Fecha(2026, 8, 16, 22), ActualizadoEn = Fecha(2026, 8, 16, 22) },
        new() { Id = 40, TemporadaId = 8, EquipoLocalId = 6, EquipoVisitanteId = 20, ProgramadoEn = Fecha(2026, 8, 23, 21), Estado = "finalizado", PuntosLocal = 102, PuntosVisitante = 96, Version = 1, FuenteId = 3, PublicadoEn = Fecha(2026, 8, 23, 23), ActualizadoEn = Fecha(2026, 8, 23, 23) },
        new() { Id = 41, TemporadaId = 8, EquipoLocalId = 21, EquipoVisitanteId = 22, ProgramadoEn = Fecha(2026, 9, 6, 19), Estado = "programado", Version = 1, ActualizadoEn = Fecha(2026, 8, 1, 10) },
        // LoL 2025 Split 2
        new() { Id = 42, TemporadaId = 9, EquipoLocalId = 27, EquipoVisitanteId = 28, ProgramadoEn = Fecha(2025, 9, 20, 18), Estado = "finalizado", PuntosLocal = 2, PuntosVisitante = 0, MejorDe = 3, Version = 1, FuenteId = 4, PublicadoEn = Fecha(2025, 9, 20, 21), ActualizadoEn = Fecha(2025, 9, 20, 21) },
        new() { Id = 43, TemporadaId = 9, EquipoLocalId = 29, EquipoVisitanteId = 30, ProgramadoEn = Fecha(2025, 10, 4, 18), Estado = "finalizado", PuntosLocal = 1, PuntosVisitante = 2, MejorDe = 3, Version = 1, FuenteId = 4, PublicadoEn = Fecha(2025, 10, 4, 21), ActualizadoEn = Fecha(2025, 10, 4, 21) },
        // LoL 2026 Split 2
        new() { Id = 44, TemporadaId = 10, EquipoLocalId = 101, EquipoVisitanteId = 102, ProgramadoEn = Fecha(2026, 10, 10, 18), Estado = "finalizado", PuntosLocal = 2, PuntosVisitante = 1, MejorDe = 3, Version = 1, FuenteId = 4, PublicadoEn = Fecha(2026, 10, 10, 21), ActualizadoEn = Fecha(2026, 10, 10, 21) },
        new() { Id = 45, TemporadaId = 10, EquipoLocalId = 103, EquipoVisitanteId = 104, ProgramadoEn = Fecha(2026, 10, 17, 18), Estado = "programado", MejorDe = 3, Version = 1, ActualizadoEn = Fecha(2026, 9, 20, 10) },
        // CS2 2026
        new() { Id = 46, TemporadaId = 11, EquipoLocalId = 23, EquipoVisitanteId = 24, ProgramadoEn = Fecha(2026, 7, 12, 19), Estado = "finalizado", PuntosLocal = 2, PuntosVisitante = 0, MejorDe = 3, Version = 1, FuenteId = 4, PublicadoEn = Fecha(2026, 7, 12, 22), ActualizadoEn = Fecha(2026, 7, 12, 22) },
        new() { Id = 47, TemporadaId = 11, EquipoLocalId = 25, EquipoVisitanteId = 27, ProgramadoEn = Fecha(2026, 7, 19, 19), Estado = "publicado", PuntosLocal = 2, PuntosVisitante = 1, MejorDe = 3, Version = 1, FuenteId = 4, PublicadoEn = Fecha(2026, 7, 19, 22), ActualizadoEn = Fecha(2026, 7, 19, 22) },
        // EA Sports FC 2026
        new() { Id = 48, TemporadaId = 12, EquipoLocalId = 105, EquipoVisitanteId = 106, ProgramadoEn = Fecha(2026, 6, 7, 18), Estado = "finalizado", PuntosLocal = 3, PuntosVisitante = 2, Version = 1, FuenteId = 5, PublicadoEn = Fecha(2026, 6, 7, 20), ActualizadoEn = Fecha(2026, 6, 7, 20) },
        new() { Id = 49, TemporadaId = 12, EquipoLocalId = 107, EquipoVisitanteId = 108, ProgramadoEn = Fecha(2026, 6, 14, 18), Estado = "finalizado", PuntosLocal = 1, PuntosVisitante = 0, Version = 1, FuenteId = 5, PublicadoEn = Fecha(2026, 6, 14, 20), ActualizadoEn = Fecha(2026, 6, 14, 20) },
        // Valorant 2026
        new() { Id = 50, TemporadaId = 13, EquipoLocalId = 23, EquipoVisitanteId = 27, ProgramadoEn = Fecha(2026, 5, 17, 19), Estado = "finalizado", PuntosLocal = 2, PuntosVisitante = 1, MejorDe = 3, Version = 1, FuenteId = 4, PublicadoEn = Fecha(2026, 5, 17, 22), ActualizadoEn = Fecha(2026, 5, 17, 22) },
        new() { Id = 51, TemporadaId = 13, EquipoLocalId = 24, EquipoVisitanteId = 29, ProgramadoEn = Fecha(2026, 5, 24, 19), Estado = "programado", MejorDe = 3, Version = 1, ActualizadoEn = Fecha(2026, 5, 1, 10) },
        // Casos de borde del plan de pruebas: en juego, cancelado y BO3 invalido (3-1).
        new() { Id = 52, TemporadaId = 10, EquipoLocalId = 109, EquipoVisitanteId = 110, ProgramadoEn = Fecha(2026, 10, 24, 18), Estado = "en_juego", PuntosLocal = 1, PuntosVisitante = 1, MejorDe = 3, Version = 1, FuenteId = 4, ActualizadoEn = Fecha(2026, 10, 24, 19) },
        new() { Id = 54, TemporadaId = 10, EquipoLocalId = 111, EquipoVisitanteId = 105, ProgramadoEn = Fecha(2026, 10, 31, 18), Estado = "finalizado", PuntosLocal = 3, PuntosVisitante = 1, MejorDe = 3, Version = 1, FuenteId = 4, PublicadoEn = Fecha(2026, 10, 31, 21), ActualizadoEn = Fecha(2026, 10, 31, 21) }
    ];

    public static readonly EventoPartido[] EventosPartido =
    [
        new() { Id = 1, PartidoId = 10, TipoEvento = "gol", MinutoORonda = "23", MetadatosJson = "{\"jugador\":\"P. Silva\"}" },
        new() { Id = 2, PartidoId = 10, TipoEvento = "gol", MinutoORonda = "67", MetadatosJson = "{\"jugador\":\"M. Pérez\"}" },
        new() { Id = 3, PartidoId = 10, TipoEvento = "tarjeta_amarilla", MinutoORonda = "41" },
        new() { Id = 4, PartidoId = 11, TipoEvento = "gol", MinutoORonda = "12" },
        new() { Id = 5, PartidoId = 11, TipoEvento = "gol", MinutoORonda = "58" },
        new() { Id = 6, PartidoId = 11, TipoEvento = "cambio", MinutoORonda = "70" },
        new() { Id = 7, PartidoId = 18, TipoEvento = "canastro", MinutoORonda = "Q3" },
        new() { Id = 8, PartidoId = 18, TipoEvento = "canastro", MinutoORonda = "Q4" },
        new() { Id = 9, PartidoId = 20, TipoEvento = "canastro", MinutoORonda = "Q2" },
        new() { Id = 10, PartidoId = 23, TipoEvento = "ronda", MinutoORonda = "1" },
        new() { Id = 11, PartidoId = 23, TipoEvento = "ronda", MinutoORonda = "2" },
        new() { Id = 12, PartidoId = 25, TipoEvento = "ronda", MinutoORonda = "3" },
        new() { Id = 13, PartidoId = 27, TipoEvento = "gol", MinutoORonda = "35" },
        new() { Id = 14, PartidoId = 48, TipoEvento = "gol", MinutoORonda = "90" }
    ];

    public static readonly RevisionResultado[] RevisionesResultado =
    [
        new() { Id = 1, PartidoId = 11, EditorUsuarioId = 3, AnteriorJson = "{\"puntosLocal\":2,\"puntosVisitante\":1}", NuevoJson = "{\"puntosLocal\":2,\"puntosVisitante\":2}", Motivo = "Empate corregido según acta oficial.", CambiadoEn = Fecha(2026, 8, 16, 10) },
        new() { Id = 2, PartidoId = 27, EditorUsuarioId = 5, AnteriorJson = "{\"puntosLocal\":1,\"puntosVisitante\":2}", NuevoJson = "{\"puntosLocal\":2,\"puntosVisitante\":1}", Motivo = "Se invirtieron los goles por error de carga.", CambiadoEn = Fecha(2025, 9, 15, 10) },
        new() { Id = 3, PartidoId = 36, EditorUsuarioId = 3, AnteriorJson = "{\"puntosLocal\":79,\"puntosVisitante\":88}", NuevoJson = "{\"puntosLocal\":88,\"puntosVisitante\":79}", Motivo = "Corrección de marcador final.", CambiadoEn = Fecha(2025, 10, 12, 10) },
        new() { Id = 4, PartidoId = 40, EditorUsuarioId = 6, AnteriorJson = "{\"puntosLocal\":96,\"puntosVisitante\":102}", NuevoJson = "{\"puntosLocal\":102,\"puntosVisitante\":96}", Motivo = "Acta de la LUB verificada.", CambiadoEn = Fecha(2026, 8, 24, 10) },
        new() { Id = 5, PartidoId = 48, EditorUsuarioId = 6, AnteriorJson = "{\"puntosLocal\":3,\"puntosVisitante\":1}", NuevoJson = "{\"puntosLocal\":3,\"puntosVisitante\":2}", Motivo = "Actualización del resultado por registro AUDV.", CambiadoEn = Fecha(2026, 6, 8, 10) }
    ];

    public static readonly Articulo[] Articulos =
    [
        new() { Id = 3, AutorUsuarioId = 2, Slug = "clasico-segundo-semestre", Titulo = "El clásico que redefine el segundo semestre", Resumen = "Peñarol y Nacional llegan con aspiraciones distintas pero igual intensidad.", Cuerpo = "La rivalidad más grande del fútbol uruguayo vuelve a escena con dos estilos contrapuestos y un plantel renovado en cada lado.", Estado = "publicado", PublicadoEn = Fecha(2026, 9, 11), ActualizadoEn = Fecha(2026, 9, 11) },
        new() { Id = 4, AutorUsuarioId = 5, Slug = "lub-arranca-temporada", Titulo = "La LUB arranca con seis equipos y un favorito claro", Resumen = "El básquetbol uruguayo inicia su temporada con expectativas altas.", Cuerpo = "Aguada y Malvín vuelven a ser los referentes, pero la nueva camada de jugadores promete sorpresas desde la primera fecha.", Estado = "publicado", PublicadoEn = Fecha(2026, 9, 7), ActualizadoEn = Fecha(2026, 9, 7) },
        new() { Id = 5, AutorUsuarioId = 2, Slug = "teros-campeones-lol", Titulo = "Teros Gaming se consagró en el Split 1", Resumen = "El equipo montevideano cerró la serie final sin perder mapas.", Cuerpo = "Con una composición agresiva desde el draft, Teros Gaming se quedó con el título de la Liga Uruguaya de League of Legends.", Estado = "publicado", PublicadoEn = Fecha(2026, 7, 16), ActualizadoEn = Fecha(2026, 7, 16) },
        new() { Id = 6, AutorUsuarioId = 5, Slug = "copa-auf-sorpresa", Titulo = "Danubio dio la sorpresa y eliminó a un grande", Resumen = "La copa sigue dejando titulares inesperados.", Cuerpo = "Un gol de contra en el segundo tiempo alcanzó para dejar fuera al favorito y meter al equipo de la Avenida 8 de Octubre en la siguiente ronda.", Estado = "publicado", PublicadoEn = Fecha(2026, 8, 10), ActualizadoEn = Fecha(2026, 8, 10) },
        new() { Id = 7, AutorUsuarioId = 3, Slug = "supercopa-definicion", Titulo = "Supercopa: definición por penales y nuevo campeón", Resumen = "Empate en el tiempo reglamentario y festejo en la tanda de penales.", Cuerpo = "Después de noventa minutos parejos, la defining se resolvió desde el punto penal con una actuación decisiva del arquero suplente.", Estado = "publicado", PublicadoEn = Fecha(2026, 2, 4), ActualizadoEn = Fecha(2026, 2, 4) },
        new() { Id = 8, AutorUsuarioId = 2, Slug = "basquet-2025-balance", Titulo = "Balance del básquetbol 2025: crecimiento y una final memorable", Resumen = "La liga cerró una temporada de alto nivel competitivo.", Cuerpo = "El campeonato 2025 dejó una final de siete partidos, récord de asistencia y una generación que ya piensa en el recambio.", Estado = "publicado", PublicadoEn = Fecha(2025, 12, 20), ActualizadoEn = Fecha(2025, 12, 20) },
        new() { Id = 9, AutorUsuarioId = 5, Slug = "cs2-liga-uruguaya", Titulo = "Counter-Strike 2 ya tiene liga uruguaya", Resumen = "Seis equipos compiten por el primer título nacional.", Cuerpo = "La escena local de CS2 dio un salto con un torneo regular, transmisiones semanales y un sistema de ranking por mapas.", Estado = "publicado", PublicadoEn = Fecha(2026, 7, 20), ActualizadoEn = Fecha(2026, 7, 20) },
        new() { Id = 10, AutorUsuarioId = 2, Slug = "ea-fc-final-nacional", Titulo = "La final de EA Sports FC se jugó hasta el último minuto", Resumen = "Tres goles en el cierre definieron el campeonato digital.", Cuerpo = "La competencia de fútbol virtual reunió a ocho jugadores y terminó con una remontada que quedó en la memoria de la comunidad.", Estado = "publicado", PublicadoEn = Fecha(2026, 6, 15), ActualizadoEn = Fecha(2026, 6, 15) },
        new() { Id = 11, AutorUsuarioId = 6, Slug = "valorant-nueva-liga", Titulo = "Valorant suma una liga nacional con seis equipos", Resumen = "El shooter táctico se incorpora al calendario esports uruguayo.", Cuerpo = "Con formato de mejor de tres y playoffs a fin de año, la nueva liga busca profesionalizar la escena local y dar visibilidad a los jugadores.", Estado = "publicado", PublicadoEn = Fecha(2026, 5, 25), ActualizadoEn = Fecha(2026, 5, 25) },
        new() { Id = 12, AutorUsuarioId = 2, Slug = "agenda-fin-de-semana", Titulo = "Agenda del fin de semana: todos los horarios", Resumen = "Borrador con la programación provisional de las próximas fechas.", Cuerpo = "Pendiente de confirmar los horarios de transmisión y las sedes definitivas.", Estado = "borrador", ActualizadoEn = Fecha(2026, 11, 20) },
        new() { Id = 13, AutorUsuarioId = 5, Slug = "nota-basquet-borrador", Titulo = "Reportaje con la estrella del básquetbol", Resumen = "Entrevista pendiente de revisión editorial.", Cuerpo = "Preguntas sobre el presente del equipo, la preparación física y los objetivos de la temporada.", Estado = "borrador", ActualizadoEn = Fecha(2026, 11, 21) },
        new() { Id = 14, AutorUsuarioId = 6, Slug = "entrevista-esports", Titulo = "Cómo se entrena un equipo profesional de esports", Resumen = "Rutinas, análisis de partidas y trabajo en equipo.", Cuerpo = "Los jugadores de la liga local explican su día a día y la importancia de la comunicación dentro y fuera del servidor.", Estado = "borrador", ActualizadoEn = Fecha(2026, 11, 22) },
        new() { Id = 15, AutorUsuarioId = 3, Slug = "cierre-temporada-2025", Titulo = "Cierre de temporada 2025", Resumen = "Archivo histórico con los números finales del básquetbol uruguayo.", Cuerpo = "Repaso de la temporada 2025, sus finales y el recambio que proyecta la liga para los próximos años.", Estado = "archivado", PublicadoEn = Fecha(2025, 12, 21), ActualizadoEn = Fecha(2026, 1, 5) }
    ];

    public static readonly ArticuloDeporte[] ArticulosDeporte =
    [
        new() { ArticuloId = 3, DeporteId = 1 },
        new() { ArticuloId = 4, DeporteId = 2 },
        new() { ArticuloId = 5, DeporteId = 3 },
        new() { ArticuloId = 6, DeporteId = 1 },
        new() { ArticuloId = 7, DeporteId = 1 },
        new() { ArticuloId = 8, DeporteId = 2 },
        new() { ArticuloId = 9, DeporteId = 3 },
        new() { ArticuloId = 10, DeporteId = 3 },
        new() { ArticuloId = 11, DeporteId = 3 },
        new() { ArticuloId = 12, DeporteId = 1 },
        new() { ArticuloId = 13, DeporteId = 2 },
        new() { ArticuloId = 14, DeporteId = 3 },
        new() { ArticuloId = 15, DeporteId = 2 }
    ];

    public static readonly RegistroAuditoria[] RegistrosAuditoria =
    [
        new() { Id = 1, ActorUsuarioId = 1, Accion = "crear_partido", TipoEntidad = "Partido", EntidadId = 14, OcurridoEn = Fecha(2026, 8, 1, 10) },
        new() { Id = 2, ActorUsuarioId = 1, Accion = "publicar_resultado", TipoEntidad = "Partido", EntidadId = 11, OcurridoEn = Fecha(2026, 8, 14, 22) },
        new() { Id = 3, ActorUsuarioId = 3, Accion = "corregir_resultado", TipoEntidad = "Partido", EntidadId = 11, OcurridoEn = Fecha(2026, 8, 16, 10) },
        new() { Id = 4, ActorUsuarioId = 5, Accion = "publicar_articulo", TipoEntidad = "Articulo", EntidadId = 3, OcurridoEn = Fecha(2026, 9, 11) },
        new() { Id = 5, ActorUsuarioId = 2, Accion = "crear_borrador", TipoEntidad = "Articulo", EntidadId = 12, OcurridoEn = Fecha(2026, 11, 20) },
        new() { Id = 6, ActorUsuarioId = 5, Accion = "crear_borrador", TipoEntidad = "Articulo", EntidadId = 13, OcurridoEn = Fecha(2026, 11, 21) },
        new() { Id = 7, ActorUsuarioId = 6, Accion = "publicar_articulo", TipoEntidad = "Articulo", EntidadId = 11, OcurridoEn = Fecha(2026, 5, 25) },
        new() { Id = 8, ActorUsuarioId = 3, Accion = "publicar_resultado", TipoEntidad = "Partido", EntidadId = 36, OcurridoEn = Fecha(2025, 11, 23) },
        new() { Id = 9, ActorUsuarioId = 3, Accion = "archivar_articulo", TipoEntidad = "Articulo", EntidadId = 15, OcurridoEn = Fecha(2026, 1, 5) }
    ];
}
