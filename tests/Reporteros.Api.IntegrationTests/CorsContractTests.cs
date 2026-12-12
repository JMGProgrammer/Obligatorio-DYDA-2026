using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Reporteros.Api.IntegrationTests;

public class CorsContractTests : IClassFixture<CorsWebApplicationFactory>
{
    private const string OrigenPermitido = "http://localhost:5188";
    private const string OrigenNoPermitido = "http://origen-maligno.example";

    private readonly HttpClient _clientePermitido;
    private readonly HttpClient _clienteNoPermitido;

    public CorsContractTests(CorsWebApplicationFactory factory)
    {
        _clientePermitido = factory.CreateClient();
        _clienteNoPermitido = factory.CreateClient();
    }

    [Fact]
    public async Task Get_ConOrigenPermitido_IncluyeCabeceraCors()
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, "/api/v1/deportes");
        solicitud.Headers.Add("Origin", OrigenPermitido);

        var respuesta = await _clientePermitido.SendAsync(solicitud);
        respuesta.EnsureSuccessStatusCode();

        Assert.Equal(OrigenPermitido, respuesta.Headers.GetValues("Access-Control-Allow-Origin").First());
    }

    [Fact]
    public async Task Get_ConOrigenNoPermitido_NoIncluyeCabeceraCors()
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, "/api/v1/deportes");
        solicitud.Headers.Add("Origin", OrigenNoPermitido);

        var respuesta = await _clienteNoPermitido.SendAsync(solicitud);

        Assert.False(respuesta.Headers.Contains("Access-Control-Allow-Origin"));
    }
}

public class CorsWebApplicationFactory : ReporterosWebApplicationFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("Cors:OrígenesPermitidos:0", "http://localhost:5188");
    }
}
