using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Reporteros.Api.Data;
using Reporteros.Api.Models;
using Reporteros.Api.Options;
using Reporteros.Api.Services;

namespace Reporteros.Domain.Tests;

public class SimulationTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;

    public SimulationTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
    }

    [Fact]
    public void GenerarRondasBerger_16Equipos_Produce15FechasDe8PartidosSinRepetir()
    {
        var ids = Enumerable.Range(1, 16).Select(i => (long)i).ToList();
        var rondas = FixtureGeneratorService.GenerarRondasBerger(ids);

        Assert.Equal(15, rondas.Count);
        Assert.All(rondas, r => Assert.Equal(8, r.Count));

        var todosLosCruces = rondas.SelectMany(r => r).ToList();
        Assert.Equal(120, todosLosCruces.Count);
        Assert.All(todosLosCruces, c => Assert.NotEqual(c.LocalId, c.VisitanteId));
    }

    [Fact]
    public async Task AvanzarAsync_SimulaPartidoDeProgramadoAFinalizadoYPublicaNoticia()
    {
        var opts = Options.Create(new SimulacionOptions
        {
            Activa = true,
            VelocidadMultiplicador = 1,
            AutoGenerarFixtures = false,
            AutoPublicarNoticias = true,
            ProbabilidadSuspensionPorcentaje = 0
        });

        var fixtureGen = new FixtureGeneratorService(_context, opts);
        var newsGen = new NewsGeneratorService(_context, opts);
        var sim = new SimulationTickService(_context, fixtureGen, newsGen, opts);

        var estado = await sim.ObtenerEstadoAsync();
        var inicioPartido = estado.FechaSimuladaActual.AddMinutes(30);

        var partido = new Partido
        {
            TemporadaId = 1,
            EquipoLocalId = 1,
            EquipoVisitanteId = 2,
            ProgramadoEn = inicioPartido,
            Estado = "programado",
            FuenteId = opts.Value.FuenteSimulacionId
        };
        var editorial = new Partido { TemporadaId = 1, EquipoLocalId = 2, EquipoVisitanteId = 1, ProgramadoEn = inicioPartido, Estado = "programado" };
        _context.Partidos.AddRange(partido, editorial);
        await _context.SaveChangesAsync();

        // Avanzar 1 hora: el partido debe estar en_juego
        var tick1 = await sim.AvanzarAsync(TimeSpan.FromHours(1));
        var p1 = await _context.Partidos.AsNoTracking().FirstAsync(x => x.Id == partido.Id);
        Assert.Equal("en_juego", p1.Estado);
        Assert.True(tick1.PartidosIniciados >= 1);

        // Avanzar 3 horas más: el partido debe finalizar y generar crónica publicada
        var tick2 = await sim.AvanzarAsync(TimeSpan.FromHours(3));
        var p2 = await _context.Partidos.AsNoTracking().FirstAsync(x => x.Id == partido.Id);
        Assert.Equal("finalizado", p2.Estado);
        Assert.NotNull(p2.PuntosLocal);
        Assert.NotNull(p2.PuntosVisitante);
        Assert.True(tick2.PartidosFinalizados >= 1);
        Assert.True(tick2.NoticiasGeneradas >= 1);
        Assert.Equal("programado", (await _context.Partidos.AsNoTracking().SingleAsync(p => p.Id == editorial.Id)).Estado);

        var cronica = await _context.Articulos
            .FirstOrDefaultAsync(a => a.Slug == $"cronica-penarol-nacional-{partido.Id}");
        Assert.NotNull(cronica);
        Assert.Equal("publicado", cronica!.Estado);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
