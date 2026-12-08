using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Reporteros.Api.Data;
using Reporteros.Api.DTOs;
using Reporteros.Api.Models;
using Reporteros.Api.Services;

namespace Reporteros.Domain.Tests;

public class PartidoServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;

    public PartidoServiceTests()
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
    public async Task PublicarResultadoAsync_UpdatesScoreVersionAndAuditLogs()
    {
        var service = new PartidoService(_context);
        var partido = await _context.Partidos.AsNoTracking().FirstAsync();
        var versionInicial = partido.Version;
        var revisionesAntes = await _context.RevisionesResultado.CountAsync(r => r.PartidoId == partido.Id);
        var auditoriasAntes = await _context.RegistrosAuditoria.CountAsync(a => a.EntidadId == partido.Id && a.TipoEntidad == "Partido");

        var resultado = await service.PublicarResultadoAsync(partido.Id, 1, new PartidoResultadoDTO
        {
            PuntosLocal = 4,
            PuntosVisitante = 2,
            Estado = "finalizado",
            Version = versionInicial,
            Motivo = "Resultado oficial verificado"
        });

        Assert.Equal(4, resultado.PuntosLocal);
        Assert.Equal(2, resultado.PuntosVisitante);
        Assert.Equal("finalizado", resultado.Estado);
        Assert.Equal(versionInicial + 1, resultado.Version);
        Assert.NotNull(resultado.PublicadoEn);

        var revisionesDespues = await _context.RevisionesResultado.CountAsync(r => r.PartidoId == partido.Id);
        var auditoriasDespues = await _context.RegistrosAuditoria.CountAsync(a => a.EntidadId == partido.Id && a.TipoEntidad == "Partido");
        Assert.Equal(revisionesAntes + 1, revisionesDespues);
        Assert.Equal(auditoriasAntes + 1, auditoriasDespues);
    }

    [Fact]
    public async Task PublicarResultadoAsync_ThrowsOnVersionMismatch_WithoutPersistingChanges()
    {
        var service = new PartidoService(_context);
        var partido = await _context.Partidos.AsNoTracking().FirstAsync();
        var revisionesAntes = await _context.RevisionesResultado.CountAsync(r => r.PartidoId == partido.Id);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.PublicarResultadoAsync(partido.Id, 1, new PartidoResultadoDTO
            {
                PuntosLocal = 9,
                PuntosVisitante = 9,
                Estado = "finalizado",
                Version = partido.Version + 99,
                Motivo = "Versión inválida"
            }));

        var partidoDespues = await _context.Partidos.AsNoTracking().FirstAsync(p => p.Id == partido.Id);
        var revisionesDespues = await _context.RevisionesResultado.CountAsync(r => r.PartidoId == partido.Id);
        Assert.Equal(partido.Version, partidoDespues.Version);
        Assert.Equal(revisionesAntes, revisionesDespues);
    }

    [Fact]
    public async Task CrearAsync_ThrowsArgumentException_WhenLocalEqualsVisitante()
    {
        var service = new PartidoService(_context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CrearAsync(new PartidoCreateDTO
            {
                TemporadaId = 1,
                EquipoLocalId = 1,
                EquipoVisitanteId = 1,
                ProgramadoEn = DateTime.UtcNow.AddDays(2),
                Estado = "programado"
            }));
    }

    [Fact]
    public async Task PublicarResultadoAsync_RechazaBO3Invalido_YConservaMarcador()
    {
        var partido = await _context.Partidos.AsNoTracking().SingleAsync(p => p.Id == 8);
        var service = new PartidoService(_context);

        await Assert.ThrowsAsync<ArgumentException>(() => service.PublicarResultadoAsync(partido.Id, 1, new PartidoResultadoDTO
        {
            Estado = "corregido",
            Version = partido.Version,
            PuntosLocal = 3,
            PuntosVisitante = 1,
            Motivo = "Prueba BO3"
        }));

        var guardado = await _context.Partidos.AsNoTracking().SingleAsync(p => p.Id == partido.Id);
        Assert.Equal(partido.Version, guardado.Version);
        Assert.Equal(partido.PuntosLocal, guardado.PuntosLocal);
        Assert.Equal(partido.PuntosVisitante, guardado.PuntosVisitante);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
