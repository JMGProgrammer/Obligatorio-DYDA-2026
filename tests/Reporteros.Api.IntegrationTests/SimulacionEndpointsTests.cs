using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Reporteros.Api.DTOs;

namespace Reporteros.Api.IntegrationTests;

public class SimulacionEndpointsTests : IClassFixture<ReporterosWebApplicationFactory>
{
    private readonly HttpClient _client;

    public SimulacionEndpointsTests(ReporterosWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetEstadoSimulacion_RetornaValoresPorDefecto()
    {
        var resp = await _client.GetAsync("/api/v1/simulacion/estado");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);

        var estado = await resp.Content.ReadFromJsonAsync<EstadoSimulacionReadDTO>();
        Assert.NotNull(estado);
        Assert.True(estado!.Activa);
        Assert.Equal(1, estado.VelocidadMultiplicador);
        Assert.True(estado.AutoPublicarNoticias);
        Assert.True(estado.AutoGenerarFixtures);
    }

    [Fact]
    public async Task AvanzarSimulacion_SinAuth_Retorna401_YConAdmin_AvanzaReloj()
    {
        var sinAuth = await _client.PostAsJsonAsync("/api/v1/simulacion/avanzar", new SimulacionAvanceDTO { Horas = 2 });
        Assert.Equal(HttpStatusCode.Unauthorized, sinAuth.StatusCode);

        // Login como admin de prueba
        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDTO
        {
            Correo = "test-admin@reporteros.uy",
            Password = "Test1234!"
        });
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);
        var login = await loginResp.Content.ReadFromJsonAsync<LoginResponseDTO>();
        Assert.NotNull(login);

        var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/simulacion/avanzar")
        {
            Content = JsonContent.Create(new SimulacionAvanceDTO { Dias = 1, Horas = 0 })
        };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);

        var resp = await _client.SendAsync(req);
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);

        var tick = await resp.Content.ReadFromJsonAsync<SimulacionTickResultDTO>();
        Assert.NotNull(tick);
        Assert.True(tick!.FixturesGenerados > 0);
    }

    [Fact]
    public async Task GetEquipos_IncluyeClubes2026DePrimeraYLub()
    {
        var equipos = await _client.GetFromJsonAsync<List<EquipoReadDTO>>("/api/v1/equipos");
        Assert.NotNull(equipos);

        Assert.Contains(equipos!, e => e.Slug == "albion");
        Assert.Contains(equipos!, e => e.Slug == "montevideo-city-torque");
        Assert.Contains(equipos!, e => e.Slug == "bigua");
        Assert.Contains(equipos!, e => e.Slug == "urunday-universitario");
    }
}
