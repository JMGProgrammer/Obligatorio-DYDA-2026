using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Reporteros.Api.Data;
using Reporteros.Api.Models;
using Reporteros.Api.Services;

namespace Reporteros.Domain.Tests;

public class StandingsServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;

    public StandingsServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;
        _context = new AppDbContext(options);
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
        ClearSeed();
    }

    private void ClearSeed()
    {
        // Orden correcto: se borran primero las tablas hijas y luego las padres,
        // de lo contrario SQLite falla con "FOREIGN KEY constraint failed".
        string[] tables =
        [
            "RegistrosAuditoria",
            "RevisionesResultado",
            "EventosPartido",
            "ArticulosDeporte",
            "Articulos",
            "Partidos",
            "EquiposTemporada",
            "Fuentes",
            "Temporadas",
            "Competiciones",
            "Equipos",
            "Usuarios",
            "Juegos",
            "Deportes"
        ];
        foreach (var table in tables)
            _context.Database.ExecuteSqlRaw(string.Concat("DELETE FROM ", table));
    }

    [Fact]
    public async Task ObtenerPorTemporadaAsync_ReturnsStandings_ForFutbol()
    {
        // Arrange
        await SeedFutbolDatasetAsync();

        var service = new StandingsService(_context);

        // Act
        var result = await service.ObtenerPorTemporadaAsync(1000);

        // Assert
        Assert.Equal(3, result.Count);
        // equipo1: 6 pts (2 victorias)
        // equipo2: 1 pt (empate + derrota)
        // equipo3: 1 pt (empate + derrota)
        // Desempate por DG: equipo1 (+3), equipo2 (-1), equipo3 (-2)
        Assert.Equal(1000, result[0].EquipoId);
        Assert.Equal(1001, result[1].EquipoId);
        Assert.Equal(1002, result[2].EquipoId);
        Assert.Equal(6, result[0].Pts);
        Assert.Equal(1, result[1].Pts);
        Assert.Equal(1, result[2].Pts);
    }

    [Fact]
    public async Task ObtenerPorTemporadaAsync_ReturnsStandings_ForBasquetbol()
    {
        // Arrange
        await SeedBasquetbolDatasetAsync();

        var service = new StandingsService(_context);

        // Act
        var result = await service.ObtenerPorTemporadaAsync(1001);

        // Assert
        Assert.Equal(2, result.Count);
        // Básquetbol: victoria=2, empate=1, derrota=0
        // equipo1: 1 victoria (2) + 1 empate (1) = 3 pts
        // equipo2: 1 derrota (0) + 1 empate (1) = 1 pt
        Assert.Equal(1000, result[0].EquipoId);
        Assert.Equal(1001, result[1].EquipoId);
        Assert.Equal(3, result[0].Pts);
        Assert.Equal(1, result[1].Pts);
    }

    [Fact]
    public async Task ObtenerPorTemporadaAsync_ReturnsStandings_ForEsports()
    {
        // Arrange
        await SeedEsportsDatasetAsync();

        var service = new StandingsService(_context);

        // Act
        var result = await service.ObtenerPorTemporadaAsync(1002);

        // Assert
        Assert.Equal(2, result.Count);
        // Esports: victoria=3, empate=0, derrota=0
        // equipo1: 1 victoria = 3 pts
        // equipo2: 1 derrota = 0 pts
        Assert.Equal(1000, result[0].EquipoId);
        Assert.Equal(1001, result[1].EquipoId);
        Assert.Equal(3, result[0].Pts);
        Assert.Equal(0, result[1].Pts);
    }

    [Fact]
    public async Task ObtenerPorTemporadaAsync_IgnoresNonFinalizedMatches()
    {
        // Arrange
        await SeedFutbolDatasetAsync();
        // Agregar partido programado que no debe contarse
        _context.Partidos.Add(new Partido
        {
            Id = 1003,
            TemporadaId = 1000,
            EquipoLocalId = 1000,
            EquipoVisitanteId = 1001,
            ProgramadoEn = DateTime.UtcNow,
            Estado = "programado",
            Version = 1,
            ActualizadoEn = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        var service = new StandingsService(_context);

        // Act
        var result = await service.ObtenerPorTemporadaAsync(1000);

        // Assert
        // El partido programado no cambia los puntos
        Assert.Equal(6, result[0].Pts);
        Assert.Equal(1, result[1].Pts);
    }

    private async Task SeedFutbolDatasetAsync()
    {
        _context.Deportes.Add(new Deporte { Id = 1, Slug = "futbol-test", Nombre = "Fútbol Test", Tipo = "tradicional" });
        _context.Competiciones.Add(new Competicion { Id = 1000, DeporteId = 1, Nombre = "Competicion Test", Ambito = "nacional", Formato = "liga" });
        _context.Temporadas.Add(new Temporada { Id = 1000, CompeticionId = 1000, Etiqueta = "2026", Inicio = DateTime.UtcNow, Fin = DateTime.UtcNow.AddDays(90), Estado = "en_curso" });
        _context.Equipos.AddRange(
            new Equipo { Id = 1000, Nombre = "Equipo1", Slug = "equipo1-test", Region = "Test" },
            new Equipo { Id = 1001, Nombre = "Equipo2", Slug = "equipo2-test", Region = "Test" },
            new Equipo { Id = 1002, Nombre = "Equipo3", Slug = "equipo3-test", Region = "Test" }
        );
        _context.EquiposTemporada.AddRange(
            new EquipoTemporada { Id = 1000, TemporadaId = 1000, EquipoId = 1000 },
            new EquipoTemporada { Id = 1001, TemporadaId = 1000, EquipoId = 1001 },
            new EquipoTemporada { Id = 1002, TemporadaId = 1000, EquipoId = 1002 }
        );
        _context.Partidos.AddRange(
            new Partido { Id = 1000, TemporadaId = 1000, EquipoLocalId = 1000, EquipoVisitanteId = 1001, ProgramadoEn = DateTime.UtcNow, Estado = "finalizado", PuntosLocal = 2, PuntosVisitante = 1, Version = 1, ActualizadoEn = DateTime.UtcNow },
            new Partido { Id = 1001, TemporadaId = 1000, EquipoLocalId = 1001, EquipoVisitanteId = 1002, ProgramadoEn = DateTime.UtcNow, Estado = "finalizado", PuntosLocal = 0, PuntosVisitante = 0, Version = 1, ActualizadoEn = DateTime.UtcNow },
            new Partido { Id = 1002, TemporadaId = 1000, EquipoLocalId = 1002, EquipoVisitanteId = 1000, ProgramadoEn = DateTime.UtcNow, Estado = "finalizado", PuntosLocal = 1, PuntosVisitante = 3, Version = 1, ActualizadoEn = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();
    }

    private async Task SeedBasquetbolDatasetAsync()
    {
        _context.Deportes.Add(new Deporte { Id = 2, Slug = "basquetbol-test", Nombre = "Básquetbol Test", Tipo = "tradicional" });
        _context.Competiciones.Add(new Competicion { Id = 1001, DeporteId = 2, Nombre = "Competicion Basquet", Ambito = "nacional", Formato = "liga" });
        _context.Temporadas.Add(new Temporada { Id = 1001, CompeticionId = 1001, Etiqueta = "2026", Inicio = DateTime.UtcNow, Fin = DateTime.UtcNow.AddDays(90), Estado = "en_curso" });
        _context.Equipos.AddRange(
            new Equipo { Id = 1000, Nombre = "EquipoA", Slug = "equipoa-test", Region = "Test" },
            new Equipo { Id = 1001, Nombre = "EquipoB", Slug = "equipob-test", Region = "Test" }
        );
        _context.EquiposTemporada.AddRange(
            new EquipoTemporada { Id = 1003, TemporadaId = 1001, EquipoId = 1000 },
            new EquipoTemporada { Id = 1004, TemporadaId = 1001, EquipoId = 1001 }
        );
        _context.Partidos.AddRange(
            new Partido { Id = 1004, TemporadaId = 1001, EquipoLocalId = 1000, EquipoVisitanteId = 1001, ProgramadoEn = DateTime.UtcNow, Estado = "finalizado", PuntosLocal = 85, PuntosVisitante = 80, Version = 1, ActualizadoEn = DateTime.UtcNow },
            new Partido { Id = 1005, TemporadaId = 1001, EquipoLocalId = 1001, EquipoVisitanteId = 1000, ProgramadoEn = DateTime.UtcNow, Estado = "finalizado", PuntosLocal = 70, PuntosVisitante = 70, Version = 1, ActualizadoEn = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();
    }

    private async Task SeedEsportsDatasetAsync()
    {
        _context.Deportes.Add(new Deporte { Id = 3, Slug = "esports-test", Nombre = "Esports Test", Tipo = "esports" });
        _context.Competiciones.Add(new Competicion { Id = 1002, DeporteId = 3, Nombre = "Competicion Esports", Ambito = "nacional", Formato = "liga" });
        _context.Temporadas.Add(new Temporada { Id = 1002, CompeticionId = 1002, Etiqueta = "2026", Inicio = DateTime.UtcNow, Fin = DateTime.UtcNow.AddDays(90), Estado = "en_curso" });
        _context.Equipos.AddRange(
            new Equipo { Id = 1000, Nombre = "TeamA", Slug = "teama-test", Region = "Test" },
            new Equipo { Id = 1001, Nombre = "TeamB", Slug = "teamb-test", Region = "Test" }
        );
        _context.EquiposTemporada.AddRange(
            new EquipoTemporada { Id = 1005, TemporadaId = 1002, EquipoId = 1000 },
            new EquipoTemporada { Id = 1006, TemporadaId = 1002, EquipoId = 1001 }
        );
        _context.Partidos.AddRange(
            new Partido { Id = 1006, TemporadaId = 1002, EquipoLocalId = 1000, EquipoVisitanteId = 1001, ProgramadoEn = DateTime.UtcNow, Estado = "finalizado", PuntosLocal = 2, PuntosVisitante = 0, MejorDe = 3, Version = 1, ActualizadoEn = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
