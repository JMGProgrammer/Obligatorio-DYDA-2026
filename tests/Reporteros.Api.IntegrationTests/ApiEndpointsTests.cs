using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Reporteros.Api.DTOs;

namespace Reporteros.Api.IntegrationTests;

public class ApiEndpointsTests : IClassFixture<ReporterosWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ApiEndpointsTests(ReporterosWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> LoginAndGetTokenAsync(string correo, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDTO
        {
            Correo = correo,
            Password = password
        });
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponseDTO>();
        Assert.NotNull(login);
        Assert.False(string.IsNullOrWhiteSpace(login.Token));
        return login.Token;
    }

    [Fact]
    public async Task PublicEndpoints_ReturnExpectedData()
    {
        var deportes = await _client.GetFromJsonAsync<List<DeporteReadDTO>>("/api/v1/deportes");
        var temporadas = await _client.GetFromJsonAsync<List<TemporadaReadDTO>>("/api/v1/temporadas");
        var partidos = await _client.GetFromJsonAsync<List<PartidoReadDTO>>("/api/v1/partidos/por-temporada/1");
        var standings = await _client.GetFromJsonAsync<List<StandingsReadDTO>>("/api/v1/temporadas/1/clasificacion");
        var articulos = await _client.GetFromJsonAsync<List<ArticuloReadDTO>>("/api/v1/articulos");
        var competicion = await _client.GetFromJsonAsync<CompeticionReadDTO>("/api/v1/competiciones/1");
        var competicionInexistente = await _client.GetAsync("/api/v1/competiciones/99999");
        var perfilEquipo = await _client.GetFromJsonAsync<EquipoPerfilDTO>("/api/v1/equipos/1/perfil");
        var perfilInexistente = await _client.GetAsync("/api/v1/equipos/99999/perfil");

        Assert.NotNull(deportes);
        Assert.NotEmpty(deportes);
        Assert.NotNull(temporadas);
        Assert.NotEmpty(temporadas);
        Assert.NotNull(partidos);
        Assert.NotEmpty(partidos);
        Assert.NotNull(standings);
        Assert.NotNull(articulos);
        Assert.NotNull(competicion);
        Assert.Equal(1, competicion.Id);
        Assert.Equal(HttpStatusCode.NotFound, competicionInexistente.StatusCode);
        Assert.NotNull(perfilEquipo);
        Assert.Equal(1, perfilEquipo.Id);
        Assert.NotEmpty(perfilEquipo.Temporadas);
        Assert.NotEmpty(perfilEquipo.Partidos);
        Assert.NotNull(perfilEquipo.Titulos);
        Assert.All(perfilEquipo.Titulos, titulo => Assert.True(titulo.Puntos > 0));
        Assert.Equal(HttpStatusCode.NotFound, perfilInexistente.StatusCode);
    }

    [Fact]
    public async Task EquipoPerfil_SinHistorial_ReturnsEmptyCollections()
    {
        var token = await LoginAndGetTokenAsync("test-admin@reporteros.uy", "Test1234!");
        var slug = $"sin-historial-{Guid.NewGuid():N}";
        using var crear = new HttpRequestMessage(HttpMethod.Post, "/api/v1/equipos")
        {
            Content = JsonContent.Create(new EquipoCreateDTO
            {
                Nombre = "Equipo sin historial",
                Slug = slug,
                Region = "Montevideo"
            })
        };
        crear.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var creadoResponse = await _client.SendAsync(crear);
        creadoResponse.EnsureSuccessStatusCode();
        var creado = await creadoResponse.Content.ReadFromJsonAsync<EquipoReadDTO>();
        Assert.NotNull(creado);

        var perfil = await _client.GetFromJsonAsync<EquipoPerfilDTO>($"/api/v1/equipos/{creado.Id}/perfil");
        Assert.NotNull(perfil);
        Assert.Equal(creado.Id, perfil.Id);
        Assert.Empty(perfil.Titulos);
        Assert.Empty(perfil.Temporadas);
        Assert.Empty(perfil.Partidos);
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDTO
        {
            Correo = "test-editor@reporteros.uy",
            Password = "WrongPassword!"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PublicarResultado_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.PutAsJsonAsync("/api/v1/partidos/1/resultado", new PartidoResultadoDTO
        {
            PuntosLocal = 2,
            PuntosVisitante = 1,
            Estado = "finalizado",
            Version = 1,
            Motivo = "Sin token"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PublicarResultado_WithVisitanteRole_ReturnsForbidden()
    {
        var token = await LoginAndGetTokenAsync("test-visitante@reporteros.uy", "Test1234!");
        using var request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/partidos/1/resultado")
        {
            Content = JsonContent.Create(new PartidoResultadoDTO
            {
                PuntosLocal = 2,
                PuntosVisitante = 1,
                Estado = "finalizado",
                Version = 1,
                Motivo = "Intento sin permiso"
            })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task PublicarResultado_IncrementsVersion_AndRejectsStaleVersionWithConflict()
    {
        var partidos = await _client.GetFromJsonAsync<List<PartidoReadDTO>>("/api/v1/partidos/por-temporada/1");
        Assert.NotNull(partidos);
        var partido = partidos[0];

        var token = await LoginAndGetTokenAsync("test-revisor@reporteros.uy", "Test1234!");

        // Primera actualización con versión vigente -> 200 OK
        using var validRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/partidos/{partido.Id}/resultado")
        {
            Content = JsonContent.Create(new PartidoResultadoDTO
            {
                PuntosLocal = 3,
                PuntosVisitante = 1,
                Estado = "finalizado",
                Version = partido.Version,
                Motivo = "Test integración TC-API-05"
            })
        };
        validRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var okResponse = await _client.SendAsync(validRequest);
        Assert.Equal(HttpStatusCode.OK, okResponse.StatusCode);
        var actualizado = await okResponse.Content.ReadFromJsonAsync<PartidoReadDTO>();
        Assert.NotNull(actualizado);
        Assert.Equal(partido.Version + 1, actualizado.Version);

        // Segunda actualización con la versión vieja -> 409 Conflict
        using var staleRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/partidos/{partido.Id}/resultado")
        {
            Content = JsonContent.Create(new PartidoResultadoDTO
            {
                PuntosLocal = 0,
                PuntosVisitante = 0,
                Estado = "finalizado",
                Version = partido.Version,
                Motivo = "Versión obsoleta"
            })
        };
        staleRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var conflictResponse = await _client.SendAsync(staleRequest);
        Assert.Equal(HttpStatusCode.Conflict, conflictResponse.StatusCode);
    }

    [Fact]
    public async Task CrearPartido_WithSameTeamsOrInvalidPayload_ReturnsBadRequest()
    {
        var token = await LoginAndGetTokenAsync("test-editor@reporteros.uy", "Test1234!");

        using var sameTeamRequest = new HttpRequestMessage(HttpMethod.Post, "/api/v1/partidos")
        {
            Content = JsonContent.Create(new PartidoCreateDTO
            {
                TemporadaId = 1,
                EquipoLocalId = 1,
                EquipoVisitanteId = 1,
                ProgramadoEn = DateTime.UtcNow.AddDays(1),
                Estado = "programado"
            })
        };
        sameTeamRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var sameTeamResponse = await _client.SendAsync(sameTeamRequest);
        Assert.Equal(HttpStatusCode.BadRequest, sameTeamResponse.StatusCode);

        using var invalidJsonRequest = new HttpRequestMessage(HttpMethod.Post, "/api/v1/partidos")
        {
            Content = new StringContent("{ invalid json", Encoding.UTF8, "application/json")
        };
        invalidJsonRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var invalidJsonResponse = await _client.SendAsync(invalidJsonRequest);
        Assert.Equal(HttpStatusCode.BadRequest, invalidJsonResponse.StatusCode);
    }
}
