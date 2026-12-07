using Reporteros.Api.Models;

namespace Reporteros.Api.Data;

/// <summary>
/// Completa los planteles de Primera División (16 clubes) y LUB (12 clubes)
/// alineados con los escudos reales incorporados en wwwroot/assets/teams/.
/// </summary>
public static class SeedDataEquipos2026
{
    public static readonly Equipo[] Equipos =
    [
        // Fútbol - 1.ª División (completando los 16 clubes)
        new() { Id = 31, Nombre = "Albion", Slug = "albion", Region = "Montevideo" },
        new() { Id = 32, Nombre = "Central Español", Slug = "central-espanol", Region = "Montevideo" },
        new() { Id = 33, Nombre = "Cerro", Slug = "cerro", Region = "Montevideo" },
        new() { Id = 34, Nombre = "Deportivo Maldonado", Slug = "deportivo-maldonado", Region = "Maldonado" },
        new() { Id = 35, Nombre = "Juventud", Slug = "juventud", Region = "Las Piedras" },
        new() { Id = 36, Nombre = "Montevideo City Torque", Slug = "montevideo-city-torque", Region = "Montevideo" },

        // Básquetbol - LUB (completando los 12 clubes)
        new() { Id = 37, Nombre = "Biguá", Slug = "bigua", Region = "Montevideo" },
        new() { Id = 38, Nombre = "Hebraica Macabi", Slug = "hebraica-macabi", Region = "Montevideo" },
        new() { Id = 39, Nombre = "Goes", Slug = "goes", Region = "Montevideo" },
        new() { Id = 40, Nombre = "Unión Atlética", Slug = "union-atletica", Region = "Montevideo" },
        new() { Id = 41, Nombre = "Urunday Universitario", Slug = "urunday-universitario", Region = "Montevideo" },
        new() { Id = 42, Nombre = "Atenas", Slug = "atenas", Region = "Montevideo" },
        new() { Id = 43, Nombre = "Larrañaga", Slug = "larranaga", Region = "Montevideo" }
    ];

    public static readonly EquipoTemporada[] EquiposTemporada =
    [
        // Temporada 1 - Campeonato Uruguayo 2026 (nuevos clubes de 1.ª)
        new() { Id = 77, TemporadaId = 1, EquipoId = 31 },
        new() { Id = 78, TemporadaId = 1, EquipoId = 32 },
        new() { Id = 79, TemporadaId = 1, EquipoId = 33 },
        new() { Id = 80, TemporadaId = 1, EquipoId = 34 },
        new() { Id = 81, TemporadaId = 1, EquipoId = 35 },
        new() { Id = 82, TemporadaId = 1, EquipoId = 36 },

        // Temporada 2 - LUB 2026 (Defensor Sporting + nuevos clubes LUB)
        new() { Id = 83, TemporadaId = 2, EquipoId = 3 },
        new() { Id = 84, TemporadaId = 2, EquipoId = 37 },
        new() { Id = 85, TemporadaId = 2, EquipoId = 38 },
        new() { Id = 86, TemporadaId = 2, EquipoId = 39 },
        new() { Id = 87, TemporadaId = 2, EquipoId = 40 },
        new() { Id = 88, TemporadaId = 2, EquipoId = 41 },
        new() { Id = 89, TemporadaId = 2, EquipoId = 42 },
        new() { Id = 90, TemporadaId = 2, EquipoId = 43 }
    ];
}
