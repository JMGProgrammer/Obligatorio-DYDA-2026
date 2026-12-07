using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Reporteros.Web.DTOs;

namespace Reporteros.Web.Services.ApiClients;

/// <summary>
/// Cliente tipado de la API. El token se agrega a cada solicitud desde el TokenStorage
/// del circuito Blazor: un DelegatingHandler de IHttpClientFactory vive en otro scope
/// y no ve la sesión del usuario.
/// </summary>
public sealed class ReporterosApiClient(HttpClient httpClient, TokenStorage tokens)
{
    private readonly HttpClient _http = httpClient;
    private readonly TokenStorage _tokens = tokens;

    public async Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var solicitud = CrearSolicitud(HttpMethod.Get, "health");
            using var respuesta = await _http.SendAsync(solicitud, cancellationToken);
            return respuesta.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }

    public async Task<LoginResponseDTO?> LoginAsync(LoginRequestDTO input, CancellationToken cancellationToken = default)
    {
        using var solicitud = CrearSolicitud(HttpMethod.Post, "api/v1/auth/login", input);
        using var respuesta = await _http.SendAsync(solicitud, cancellationToken);
        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            return null;
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<LoginResponseDTO>(cancellationToken);
    }

    public Task<List<DeporteReadDTO>> GetDeportesAsync(CancellationToken cancellationToken = default)
        => LeerListaAsync<DeporteReadDTO>("api/v1/deportes", cancellationToken);

    public Task<List<CompeticionReadDTO>> GetCompeticionesAsync(CancellationToken cancellationToken = default)
        => LeerListaAsync<CompeticionReadDTO>("api/v1/competiciones", cancellationToken);

    public async Task<CompeticionReadDTO?> GetCompeticionPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        using var solicitud = CrearSolicitud(HttpMethod.Get, $"api/v1/competiciones/{id}");
        using var respuesta = await _http.SendAsync(solicitud, cancellationToken);
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return null;
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<CompeticionReadDTO>(cancellationToken);
    }

    public Task<List<TemporadaReadDTO>> GetTemporadasAsync(CancellationToken cancellationToken = default)
        => LeerListaAsync<TemporadaReadDTO>("api/v1/temporadas", cancellationToken);

    public Task<List<TemporadaReadDTO>> GetTemporadasPorCompeticionAsync(long competicionId, CancellationToken cancellationToken = default)
        => LeerListaAsync<TemporadaReadDTO>($"api/v1/temporadas/por-competicion/{competicionId}", cancellationToken);

    public Task<List<EquipoReadDTO>> GetEquiposAsync(CancellationToken cancellationToken = default)
        => LeerListaAsync<EquipoReadDTO>("api/v1/equipos", cancellationToken);

    public async Task<EquipoPerfilDTO?> GetEquipoPerfilAsync(long id, CancellationToken cancellationToken = default)
    {
        using var solicitud = CrearSolicitud(HttpMethod.Get, $"api/v1/equipos/{id}/perfil");
        using var respuesta = await _http.SendAsync(solicitud, cancellationToken);
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return null;
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<EquipoPerfilDTO>(cancellationToken);
    }

    public Task<List<StandingsReadDTO>> GetStandingsAsync(long temporadaId, CancellationToken cancellationToken = default)
        => LeerListaAsync<StandingsReadDTO>($"api/v1/temporadas/{temporadaId}/clasificacion", cancellationToken);

    public Task<List<PartidoReadDTO>> GetPartidosPorTemporadaAsync(long temporadaId, CancellationToken cancellationToken = default)
        => LeerListaAsync<PartidoReadDTO>($"api/v1/partidos/por-temporada/{temporadaId}", cancellationToken);

    public Task<List<PartidoReadDTO>> GetPartidosPorFechaAsync(DateTime fecha, long? deporteId = null, CancellationToken cancellationToken = default)
    {
        var url = $"api/v1/partidos?fecha={fecha:yyyy-MM-dd}";
        if (deporteId.HasValue)
            url += $"&deporteId={deporteId.Value}";
        return LeerListaAsync<PartidoReadDTO>(url, cancellationToken);
    }

    public async Task<PartidoReadDTO?> GetPartidoPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        using var solicitud = CrearSolicitud(HttpMethod.Get, $"api/v1/partidos/{id}");
        using var respuesta = await _http.SendAsync(solicitud, cancellationToken);
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return null;
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<PartidoReadDTO>(cancellationToken);
    }

    public Task<CompeticionReadDTO> CrearCompeticionAsync(CompeticionCreateDTO input, CancellationToken cancellationToken = default)
        => EscribirAsync<CompeticionReadDTO>(HttpMethod.Post, "api/v1/competiciones", input, cancellationToken);

    public Task<PartidoReadDTO> CrearPartidoAsync(PartidoCreateDTO input, CancellationToken cancellationToken = default)
        => EscribirAsync<PartidoReadDTO>(HttpMethod.Post, "api/v1/partidos", input, cancellationToken);

    public Task<List<ArticuloReadDTO>> GetArticulosAsync(CancellationToken cancellationToken = default)
        => LeerListaAsync<ArticuloReadDTO>("api/v1/articulos", cancellationToken);

    public async Task<ArticuloReadDTO?> GetArticuloPorSlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        using var solicitud = CrearSolicitud(HttpMethod.Get, $"api/v1/articulos/{slug}");
        using var respuesta = await _http.SendAsync(solicitud, cancellationToken);
        if (!respuesta.IsSuccessStatusCode)
            return null;
        return await respuesta.Content.ReadFromJsonAsync<ArticuloReadDTO>(cancellationToken);
    }

    public Task<ArticuloReadDTO> CrearArticuloAsync(ArticuloCreateDTO input, CancellationToken cancellationToken = default)
        => EscribirAsync<ArticuloReadDTO>(HttpMethod.Post, "api/v1/admin/articulos", input, cancellationToken);

    public Task<PartidoReadDTO> PublicarResultadoAsync(long id, PartidoResultadoDTO input, CancellationToken cancellationToken = default)
        => EscribirAsync<PartidoReadDTO>(HttpMethod.Put, $"api/v1/partidos/{id}/resultado", input, cancellationToken);

    public Task<ArticuloReadDTO> PublicarArticuloAsync(long id, CancellationToken cancellationToken = default)
        => EscribirAsync<ArticuloReadDTO>(HttpMethod.Post, $"api/v1/admin/articulos/{id}/publish", null, cancellationToken);

    public async Task<EstadoSimulacionReadDTO?> GetEstadoSimulacionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var solicitud = CrearSolicitud(HttpMethod.Get, "api/v1/simulacion/estado");
            using var respuesta = await _http.SendAsync(solicitud, cancellationToken);
            if (!respuesta.IsSuccessStatusCode)
                return null;
            return await respuesta.Content.ReadFromJsonAsync<EstadoSimulacionReadDTO>(cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public Task<EstadoSimulacionReadDTO> ActualizarSimulacionAsync(SimulacionConfigUpdateDTO input, CancellationToken cancellationToken = default)
        => EscribirAsync<EstadoSimulacionReadDTO>(HttpMethod.Put, "api/v1/simulacion/config", input, cancellationToken);

    public Task<SimulacionTickResultDTO> AvanzarSimulacionAsync(SimulacionAvanceDTO input, CancellationToken cancellationToken = default)
        => EscribirAsync<SimulacionTickResultDTO>(HttpMethod.Post, "api/v1/simulacion/avanzar", input, cancellationToken);

    private HttpRequestMessage CrearSolicitud(HttpMethod metodo, string url, object? cuerpo = null)
    {
        var solicitud = new HttpRequestMessage(metodo, url);
        if (!string.IsNullOrWhiteSpace(_tokens.Token))
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokens.Token);
        if (cuerpo is not null)
            solicitud.Content = JsonContent.Create(cuerpo);
        return solicitud;
    }

    private async Task<List<T>> LeerListaAsync<T>(string url, CancellationToken cancellationToken)
    {
        using var solicitud = CrearSolicitud(HttpMethod.Get, url);
        using var respuesta = await _http.SendAsync(solicitud, cancellationToken);
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<List<T>>(cancellationToken) ?? new List<T>();
    }

    private async Task<T> EscribirAsync<T>(HttpMethod metodo, string url, object? cuerpo, CancellationToken cancellationToken)
    {
        using var solicitud = CrearSolicitud(metodo, url, cuerpo);
        using var respuesta = await _http.SendAsync(solicitud, cancellationToken);
        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync(cancellationToken);
            throw new ApiException(respuesta.StatusCode, detalle);
        }
        return await respuesta.Content.ReadFromJsonAsync<T>(cancellationToken)
               ?? throw new InvalidOperationException("La API respondió sin datos.");
    }
}

public sealed class ApiException(HttpStatusCode statusCode, string detalle)
    : Exception($"Error {(int)statusCode}: {detalle}")
{
    public HttpStatusCode StatusCode { get; } = statusCode;
    public string Detalle { get; } = detalle;
}
