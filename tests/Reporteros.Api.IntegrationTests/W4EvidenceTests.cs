using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reporteros.Api.Data;
using Xunit.Abstractions;

namespace Reporteros.Api.IntegrationTests;

public class W4EvidenceTests(ITestOutputHelper output) : IAsyncLifetime
{
    private readonly ReporterosWebApplicationFactory _factory = new();

    public Task InitializeAsync()
    {
        _factory.UseKestrel(options => options.Listen(IPAddress.Loopback, 0));
        return _factory.InitializeAsync();
    }

    public Task DisposeAsync() => ((IAsyncLifetime)_factory).DisposeAsync();

    [Fact]
    public async Task Curl_VerificaPermisosVersionValidacionYReversionDeAuditoria()
    {
        using var client = _factory.CreateClient();
        var baseUrl = client.BaseAddress!;
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        const string partido = "api/v1/partidos/1";
        const string resultado = partido + "/resultado";
        const string creacion = "api/v1/partidos";
        var visitante = await LoginAsync("test-visitante@reporteros.uy");
        var editor = await LoginAsync("test-editor@reporteros.uy");
        var revisor = await LoginAsync("test-revisor@reporteros.uy");

        var antes = await CurlAsync("GET", partido);
        Assert.Equal(200, antes.Status);
        using var partidoJson = JsonDocument.Parse(antes.Body);
        var version = partidoJson.RootElement.GetProperty("version").GetInt32();
        var datos = new { puntosLocal = 4, puntosVisitante = 2, estado = "finalizado", motivo = "Prueba W4" };
        // Usar version + 1 (futura/inexistente) para que pase validación Range(1,∞) pero falle concurrencia
        var obsoleto = JsonSerializer.Serialize(new { datos.puntosLocal, datos.puntosVisitante, datos.estado, datos.motivo, version = version + 1 });
        var vigente = JsonSerializer.Serialize(new { datos.puntosLocal, datos.puntosVisitante, datos.estado, datos.motivo, version });

        var prohibido = await CurlAsync("PUT", resultado, visitante, obsoleto);
        Assert.Equal(403, prohibido.Status);
        var conflicto = await CurlAsync("PUT", resultado, revisor, obsoleto);
        Assert.Equal(409, conflicto.Status);
        Assert.Equal(antes, await CurlAsync("GET", partido));

        var revisiones = await db.RevisionesResultado.CountAsync();
        var auditorias = await db.RegistrosAuditoria.CountAsync();
        await using var comando = db.Database.GetDbConnection().CreateCommand();
        comando.CommandText = """
            CREATE TEMP TRIGGER rechazar_auditoria
            BEFORE INSERT ON RegistrosAuditoria
            BEGIN
                SELECT RAISE(ABORT, 'W4: fallo de auditoria intencional');
            END;
            """;
        await comando.ExecuteNonQueryAsync();

        var fallo = await CurlAsync("PUT", resultado, revisor, vigente);
        Assert.Equal(500, fallo.Status);
        Assert.DoesNotContain("W4: fallo de auditoria intencional", fallo.Body);
        using var errorPublico = JsonDocument.Parse(fallo.Body);
        Assert.Equal(500, errorPublico.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(antes, await CurlAsync("GET", partido));
        Assert.Equal(revisiones, await db.RevisionesResultado.CountAsync());
        Assert.Equal(auditorias, await db.RegistrosAuditoria.CountAsync());

        var invalido = await CurlAsync("POST", creacion, editor, "{ invalid json");
        Assert.Equal(400, invalido.Status);
        using var problema = JsonDocument.Parse(invalido.Body);
        Assert.Equal(400, problema.RootElement.GetProperty("status").GetInt32());

        output.WriteLine($"TC-API-03: HTTP {prohibido.Status}; cuerpo vacío: {prohibido.Body.Length == 0}");
        output.WriteLine($"TC-API-05: HTTP {conflicto.Status} {conflicto.Body}");
        output.WriteLine($"TC-API-06: HTTP {fallo.Status}; partido sin cambios; revisiones {revisiones} → {revisiones}; auditorías {auditorias} → {auditorias}");
        output.WriteLine($"TC-API-07: HTTP {invalido.Status} {invalido.Body}");

        async Task<string> LoginAsync(string correo)
        {
            var respuesta = await CurlAsync("POST", "api/v1/auth/login", json: JsonSerializer.Serialize(new { correo, password = "Test1234!" }));
            Assert.Equal(200, respuesta.Status);
            using var login = JsonDocument.Parse(respuesta.Body);
            return login.RootElement.GetProperty("token").GetString()!;
        }

        async Task<(int Status, string Body)> CurlAsync(string metodo, string ruta, string? token = null, string? json = null)
        {
            var inicio = new ProcessStartInfo("curl")
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };
            string[] argumentos = ["--silent", "--show-error", "--max-time", "10", "--write-out", "\n%{http_code}", "--request", metodo, new Uri(baseUrl, ruta).AbsoluteUri];
            foreach (var argumento in argumentos)
                inicio.ArgumentList.Add(argumento);
            if (token is not null)
            {
                inicio.ArgumentList.Add("--header");
                inicio.ArgumentList.Add($"Authorization: Bearer {token}");
            }
            if (json is not null)
            {
                inicio.ArgumentList.Add("--header");
                inicio.ArgumentList.Add("Content-Type: application/json");
                inicio.ArgumentList.Add("--data-binary");
                inicio.ArgumentList.Add("@-");
            }

            using var proceso = Process.Start(inicio)!;
            var salida = proceso.StandardOutput.ReadToEndAsync();
            var error = proceso.StandardError.ReadToEndAsync();
            if (json is not null)
                await proceso.StandardInput.WriteAsync(json);
            proceso.StandardInput.Close();
            await proceso.WaitForExitAsync();
            Assert.True(proceso.ExitCode == 0, await error);
            var texto = await salida;
            var separador = texto.LastIndexOf('\n');
            return (int.Parse(texto[(separador + 1)..]), texto[..separador]);
        }
    }
}
