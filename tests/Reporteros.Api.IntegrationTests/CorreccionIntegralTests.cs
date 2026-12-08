using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Reporteros.Api.DTOs;

namespace Reporteros.Api.IntegrationTests;

public class CorreccionIntegralTests : IAsyncLifetime
{
    private readonly ReporterosWebApplicationFactory _factory = new();
    private readonly HttpClient _client;

    public CorreccionIntegralTests() => _client = _factory.CreateClient();

    public Task InitializeAsync() => _factory.InitializeAsync();

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await ((IAsyncLifetime)_factory).DisposeAsync();
    }

    [Fact]
    public async Task Registro_SiempreEsVisitante_YLaDesactivacionInvalidaLaSesion()
    {
        const string correo = "registro@reporteros.uy";
        const string password = "Solo para esta prueba!";
        var alta = await _client.PostAsJsonAsync("/api/v1/auth/registro", new { correo, password, nombreMostrado = "Nueva cuenta", rol = "admin" });
        Assert.Equal(HttpStatusCode.Created, alta.StatusCode);
        var cuenta = (await alta.Content.ReadFromJsonAsync<UsuarioInfoDTO>())!;
        Assert.Equal("visitante", cuenta.Rol);
        var token = await LoginAsync(correo, password);
        Assert.Equal(HttpStatusCode.Forbidden, (await EnviarAsync(HttpMethod.Get, "/api/v1/admin/usuarios", token)).StatusCode);
        var admin = await LoginAsync("test-admin@reporteros.uy");
        Assert.Equal(HttpStatusCode.NoContent, (await EnviarAsync(HttpMethod.Delete, $"/api/v1/admin/usuarios/{cuenta.Id}", admin)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await EnviarAsync(HttpMethod.Get, "/api/v1/auth/me", token)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.PostAsJsonAsync("/api/v1/auth/login", new { correo, password })).StatusCode);
        await LeerAsync<UsuarioInfoDTO>(await EnviarAsync(HttpMethod.Put, $"/api/v1/admin/usuarios/{cuenta.Id}", admin, new UsuarioActualizarDTO
        {
            NombreMostrado = cuenta.NombreMostrado,
            Rol = "visitante",
            Activo = true
        }));
        Assert.Equal(HttpStatusCode.Unauthorized, (await EnviarAsync(HttpMethod.Get, "/api/v1/auth/me", token)).StatusCode);
        var nuevaSesion = await LoginAsync(correo, password);
        Assert.Equal(HttpStatusCode.OK, (await EnviarAsync(HttpMethod.Get, "/api/v1/auth/me", nuevaSesion)).StatusCode);
    }

    [Fact]
    public async Task Jwt_ExpiradoONoAutentico_SeRechaza()
    {
        var vigente = await LoginAsync("test-admin@reporteros.uy");
        var handler = new JwtSecurityTokenHandler();
        var anterior = handler.ReadJwtToken(vigente);
        var config = _factory.Services.GetRequiredService<IConfiguration>();
        var vencido = new JwtSecurityToken(anterior.Issuer, anterior.Audiences.Single(), anterior.Claims.Where(c => c.Type is not ("nbf" or "exp")),
            DateTime.UtcNow.AddHours(-2), DateTime.UtcNow.AddHours(-1),
            new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)), SecurityAlgorithms.HmacSha256));
        Assert.Equal(HttpStatusCode.Unauthorized, (await EnviarAsync(HttpMethod.Get, "/api/v1/auth/me", handler.WriteToken(vencido))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await EnviarAsync(HttpMethod.Get, "/api/v1/auth/me", "no-es-un-jwt")).StatusCode);
    }

    [Fact]
    public async Task Editorial_RechazaConMotivo_ApruebaYPublicaSoloTrasRevision()
    {
        const string mesa = "/api/v1/admin/articulos";
        const string slug = "cronica-de-integracion";
        var editor = await LoginAsync("test-editor@reporteros.uy");
        var revisor = await LoginAsync("test-revisor@reporteros.uy");
        var alta = new ArticuloCreateDTO { Slug = slug, Titulo = "Crónica inicial", Resumen = "Resumen", Cuerpo = "Contenido", DeporteIds = [1] };
        var nota = await LeerAsync<ArticuloReadDTO>(await EnviarAsync(HttpMethod.Post, mesa, editor, alta), HttpStatusCode.Created);
        Assert.Equal("borrador", nota.Estado);
        var ruta = $"{mesa}/{nota.Id}";
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/v1/articulos/{slug}")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await EnviarAsync(HttpMethod.Post, ruta + "/publish", revisor)).StatusCode);
        nota = await LeerAsync<ArticuloReadDTO>(await EnviarAsync(HttpMethod.Post, $"{ruta}/revision?version={nota.Version}", editor));
        Assert.Equal(HttpStatusCode.Forbidden, (await EnviarAsync(HttpMethod.Put, ruta + "/revision", editor, new { aprobar = true, version = nota.Version })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await EnviarAsync(HttpMethod.Put, ruta + "/revision", revisor, new { aprobar = false, version = nota.Version })).StatusCode);
        nota = await LeerAsync<ArticuloReadDTO>(await EnviarAsync(HttpMethod.Put, ruta + "/revision", revisor, new { aprobar = false, version = nota.Version, motivo = "Verificar fuente" }));
        Assert.Equal("Verificar fuente", nota.MotivoRechazo);
        nota = await LeerAsync<ArticuloReadDTO>(await EnviarAsync(HttpMethod.Put, ruta, editor, new ArticuloEditarDTO
        {
            Slug = slug,
            Titulo = "Crónica corregida",
            Resumen = alta.Resumen,
            Cuerpo = alta.Cuerpo,
            DeporteIds = [2],
            Version = nota.Version
        }));
        nota = await LeerAsync<ArticuloReadDTO>(await EnviarAsync(HttpMethod.Post, $"{ruta}/revision?version={nota.Version}", editor));
        nota = await LeerAsync<ArticuloReadDTO>(await EnviarAsync(HttpMethod.Put, ruta + "/revision", revisor, new { aprobar = true, version = nota.Version }));
        Assert.Equal("aprobado", nota.Estado);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/v1/articulos/{slug}")).StatusCode);
        nota = await LeerAsync<ArticuloReadDTO>(await EnviarAsync(HttpMethod.Post, $"{ruta}/publish?version={nota.Version}", revisor));
        Assert.Equal("publicado", nota.Estado);
        Assert.Equal("Crónica corregida", (await _client.GetFromJsonAsync<ArticuloReadDTO>($"/api/v1/articulos/{slug}"))!.Titulo);
        Assert.Equal(HttpStatusCode.NoContent, (await EnviarAsync(HttpMethod.Delete, $"{ruta}?version={nota.Version}", revisor)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/v1/articulos/{slug}")).StatusCode);
    }

    [Fact]
    public async Task Partidos_ValidaInscripcionesDuplicadosEstadoMarcadorYDependencias()
    {
        var admin = await LoginAsync("test-admin@reporteros.uy");
        var editor = await LoginAsync("test-editor@reporteros.uy");
        var revisor = await LoginAsync("test-revisor@reporteros.uy");
        var encuentro = new PartidoCreateDTO { TemporadaId = 1, EquipoLocalId = 1, EquipoVisitanteId = 5, ProgramadoEn = new DateTime(2026, 5, 25, 20, 0, 0, DateTimeKind.Utc) };
        Assert.Equal(HttpStatusCode.BadRequest, (await EnviarAsync(HttpMethod.Post, "/api/v1/partidos", admin, encuentro)).StatusCode);
        encuentro.EquipoVisitanteId = 2;
        var creado = await LeerAsync<PartidoReadDTO>(await EnviarAsync(HttpMethod.Post, "/api/v1/partidos", admin, encuentro), HttpStatusCode.Created);
        Assert.Equal(HttpStatusCode.Conflict, (await EnviarAsync(HttpMethod.Post, "/api/v1/partidos", admin, encuentro)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await EnviarAsync(HttpMethod.Delete, "/api/v1/temporadas/1/equipos/1", admin)).StatusCode);
        var url = $"/api/v1/partidos/{creado.Id}/resultado";
        var marcador = new PartidoResultadoDTO { PuntosLocal = 3, PuntosVisitante = 1, Version = creado.Version };
        Assert.Equal(HttpStatusCode.Forbidden, (await EnviarAsync(HttpMethod.Put, url, editor, marcador)).StatusCode);
        marcador.PuntosLocal = -1;
        Assert.Equal(HttpStatusCode.BadRequest, (await EnviarAsync(HttpMethod.Put, url, revisor, marcador)).StatusCode);
        marcador.PuntosLocal = null;
        Assert.Equal(HttpStatusCode.BadRequest, (await EnviarAsync(HttpMethod.Put, url, revisor, marcador)).StatusCode);
        marcador.PuntosLocal = 3;
        marcador.Estado = "provisional";
        var pendiente = await LeerAsync<PartidoReadDTO>(await EnviarAsync(HttpMethod.Put, url, editor, marcador));
        Assert.Null(pendiente.PublicadoEn);
        marcador.Version = pendiente.Version;
        marcador.Estado = "finalizado";
        var oficial = await LeerAsync<PartidoReadDTO>(await EnviarAsync(HttpMethod.Put, url, revisor, marcador));
        Assert.NotNull(oficial.PublicadoEn);
        marcador.Version = oficial.Version;
        Assert.Equal(HttpStatusCode.BadRequest, (await EnviarAsync(HttpMethod.Put, url, revisor, marcador)).StatusCode);
    }

    [Fact]
    public async Task Catalogos_ActualizaYEliminaSoloLosRegistrosSinDependencias()
    {
        var admin = await LoginAsync("test-admin@reporteros.uy");
        var editor = await LoginAsync("test-editor@reporteros.uy");
        var datos = new CompeticionCreateDTO { DeporteId = 1, Nombre = "Torneo de integración", Ambito = "nacional", Formato = "liga" };
        Assert.Equal(HttpStatusCode.Forbidden, (await EnviarAsync(HttpMethod.Post, "/api/v1/competiciones", editor, datos)).StatusCode);
        var competicion = await LeerAsync<CompeticionReadDTO>(await EnviarAsync(HttpMethod.Post, "/api/v1/competiciones", admin, datos), HttpStatusCode.Created);
        datos.Nombre = "Torneo corregido";
        Assert.Equal(datos.Nombre, (await LeerAsync<CompeticionReadDTO>(await EnviarAsync(HttpMethod.Put, $"/api/v1/competiciones/{competicion.Id}", admin, datos))).Nombre);
        var temporada = await LeerAsync<TemporadaReadDTO>(await EnviarAsync(HttpMethod.Post, "/api/v1/temporadas", admin, new TemporadaCreateDTO
        {
            CompeticionId = competicion.Id,
            Etiqueta = "2026",
            Inicio = new DateTime(2026, 1, 1),
            Fin = new DateTime(2026, 12, 31)
        }), HttpStatusCode.Created);
        Assert.Equal(HttpStatusCode.Conflict, (await EnviarAsync(HttpMethod.Delete, $"/api/v1/competiciones/{competicion.Id}", admin)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await EnviarAsync(HttpMethod.Delete, $"/api/v1/temporadas/{temporada.Id}", admin)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await EnviarAsync(HttpMethod.Delete, $"/api/v1/competiciones/{competicion.Id}", admin)).StatusCode);
    }

    [Fact]
    public async Task Login_LimitaIntentosPorOrigen()
    {
        for (var i = 1; i <= 10; i++)
        {
            var respuesta = await _client.PostAsJsonAsync("/api/v1/auth/login", new { correo = "nobody@reporteros.uy", password = "No existe este usuario" });
            Assert.Equal(i == 10 ? HttpStatusCode.TooManyRequests : HttpStatusCode.Unauthorized, respuesta.StatusCode);
        }
    }

    private async Task<string> LoginAsync(string correo, string password = "Test1234!") =>
        (await LeerAsync<LoginResponseDTO>(await _client.PostAsJsonAsync("/api/v1/auth/login", new { correo, password }))).Token;

    private async Task<HttpResponseMessage> EnviarAsync(HttpMethod metodo, string url, string token, object? cuerpo = null)
    {
        using var pedido = new HttpRequestMessage(metodo, url);
        pedido.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (cuerpo is not null) pedido.Content = JsonContent.Create(cuerpo);
        return await _client.SendAsync(pedido);
    }

    private static async Task<T> LeerAsync<T>(HttpResponseMessage respuesta, HttpStatusCode esperado = HttpStatusCode.OK)
    {
        Assert.True(respuesta.StatusCode == esperado, $"Esperado: {esperado}. HTTP {respuesta.StatusCode}: {await respuesta.Content.ReadAsStringAsync()}");
        return (await respuesta.Content.ReadFromJsonAsync<T>())!;
    }
}
