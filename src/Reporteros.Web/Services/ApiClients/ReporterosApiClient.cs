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

    public async Task<PagedResult<PartidoReadDTO>> GetPartidosPorTemporadaPaginadoAsync(long temporadaId, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        using var solicitud = CrearSolicitud(HttpMethod.Get, $"api/v1/partidos/por-temporada/{temporadaId}?page={page}&pageSize={pageSize}");
        using var respuesta = await EnviarAsync(solicitud, cancellationToken);
        return await respuesta.Content.ReadFromJsonAsync<PagedResult<PartidoReadDTO>>(cancellationToken)
               ?? new PagedResult<PartidoReadDTO>([], page, pageSize, 0, 0);
    }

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

    public async Task<UsuarioInfoDTO> GetCurrentUserAsync()
    {
        using var request = CrearSolicitud(HttpMethod.Get, "api/v1/auth/me");
        using var response = await EnviarAsync(request, default);
        return (await response.Content.ReadFromJsonAsync<UsuarioInfoDTO>())!;
    }

    public Task<UsuarioInfoDTO> RegistrarAsync(UsuarioRegistroDTO input) => EscribirAsync<UsuarioInfoDTO>(HttpMethod.Post, "api/v1/auth/registro", input, default);
    public Task<List<UsuarioInfoDTO>> GetUsuariosAsync() => LeerListaAsync<UsuarioInfoDTO>("api/v1/admin/usuarios", default);
    public Task<UsuarioInfoDTO> CrearUsuarioAsync(UsuarioRegistroDTO input) => EscribirAsync<UsuarioInfoDTO>(HttpMethod.Post, "api/v1/admin/usuarios", input, default);
    public Task<UsuarioInfoDTO> ActualizarUsuarioAsync(long id, UsuarioActualizarDTO input) => EscribirAsync<UsuarioInfoDTO>(HttpMethod.Put, $"api/v1/admin/usuarios/{id}", input, default);
    public Task<List<EsportCompetitionDto>> GetEsportCompetitionsAsync(CancellationToken cancellationToken = default)
        => LeerListaAsync<EsportCompetitionDto>("api/esports/competitions", cancellationToken);

    public Task<List<EsportEditionDto>> GetEsportEditionsAsync(long competicionId, CancellationToken cancellationToken = default)
        => LeerListaAsync<EsportEditionDto>($"api/esports/competitions/{competicionId}/editions", cancellationToken);

    public Task<List<EsportTeamDto>> GetEsportTeamsByEditionAsync(long editionId, CancellationToken cancellationToken = default)
        => LeerListaAsync<EsportTeamDto>($"api/esports/editions/{editionId}/teams", cancellationToken);

    public Task<List<EsportMatchDto>> GetEsportMatchesByEditionAsync(long editionId, CancellationToken cancellationToken = default)
        => LeerListaAsync<EsportMatchDto>($"api/esports/editions/{editionId}/matches", cancellationToken);

    public Task<List<EsportStandingDto>> GetEsportStandingsAsync(long editionId, CancellationToken cancellationToken = default)
        => LeerListaAsync<EsportStandingDto>($"api/esports/editions/{editionId}/standings", cancellationToken);

    public Task<List<EsportTeamDto>> GetEsportTeamsAsync(CancellationToken cancellationToken = default)
        => LeerListaAsync<EsportTeamDto>("api/esports/teams", cancellationToken);

    public Task<List<object>> GetEsportGamesAsync(CancellationToken cancellationToken = default)
        => LeerListaAsync<object>("api/esports/games", cancellationToken);

    public Task<List<JuegoDTO>> GetJuegosAsync() => LeerListaAsync<JuegoDTO>("api/v1/admin/juegos", default);
    public Task<List<FuenteDTO>> GetFuentesAsync() => LeerListaAsync<FuenteDTO>("api/v1/admin/fuentes", default);
    public Task<List<EquipoReadDTO>> GetEquiposInscritosAsync(long id) => LeerListaAsync<EquipoReadDTO>($"api/v1/temporadas/{id}/equipos", default);
    public Task<List<PartidoReadDTO>> GetPartidosMesaAsync(long id) => LeerListaAsync<PartidoReadDTO>($"api/v1/admin/partidos/por-temporada/{id}", default);
    public Task<List<ArticuloReadDTO>> GetMesaAsync() => LeerListaAsync<ArticuloReadDTO>("api/v1/admin/articulos", default);
    public Task<ArticuloReadDTO> EditarArticuloAsync(long id, ArticuloEditarDTO input) => EscribirAsync<ArticuloReadDTO>(HttpMethod.Put, $"api/v1/admin/articulos/{id}", input, default);
    public Task<ArticuloReadDTO> EnviarArticuloAsync(long id, int version) => EscribirAsync<ArticuloReadDTO>(HttpMethod.Post, $"api/v1/admin/articulos/{id}/revision?version={version}", null, default);
    public Task<ArticuloReadDTO> RevisarArticuloAsync(long id, int version, bool aprobar, string? motivo) => EscribirAsync<ArticuloReadDTO>(HttpMethod.Put, $"api/v1/admin/articulos/{id}/revision", new { version, aprobar, motivo }, default);
    public Task<ArticuloReadDTO> PublicarArticuloAsync(long id, int version) => EscribirAsync<ArticuloReadDTO>(HttpMethod.Post, $"api/v1/admin/articulos/{id}/publish?version={version}", null, default);
    public Task ArchivarArticuloAsync(long id, int version) => AccionAsync(HttpMethod.Delete, $"api/v1/admin/articulos/{id}?version={version}");
    public Task<PartidoReadDTO> ReprogramarPartidoAsync(long id, PartidoCreateDTO input) => EscribirAsync<PartidoReadDTO>(HttpMethod.Put, $"api/v1/partidos/{id}", input, default);
    public Task CancelarPartidoAsync(long id, int version) => AccionAsync(HttpMethod.Delete, $"api/v1/partidos/{id}?version={version}");

    public Task<CompeticionReadDTO> GuardarCompeticionAsync(long id, CompeticionCreateDTO dto) => GuardarCatalogoAsync<CompeticionReadDTO>("competiciones", id, dto);
    public Task<TemporadaReadDTO> GuardarTemporadaAsync(long id, TemporadaCreateDTO dto) => GuardarCatalogoAsync<TemporadaReadDTO>("temporadas", id, dto);
    public Task<EquipoReadDTO> GuardarEquipoAsync(long id, EquipoCreateDTO dto) => GuardarCatalogoAsync<EquipoReadDTO>("equipos", id, dto);
    public Task<JuegoDTO> GuardarJuegoAsync(long id, JuegoDTO dto) => GuardarCatalogoAsync<JuegoDTO>("admin/juegos", id, dto);
    public Task<FuenteDTO> GuardarFuenteAsync(long id, FuenteDTO dto) => GuardarCatalogoAsync<FuenteDTO>("admin/fuentes", id, dto);
    public Task EliminarCompeticionAsync(long id) => AccionAsync(HttpMethod.Delete, $"api/v1/competiciones/{id}");
    public Task EliminarTemporadaAsync(long id) => AccionAsync(HttpMethod.Delete, $"api/v1/temporadas/{id}");
    public Task EliminarEquipoAsync(long id) => AccionAsync(HttpMethod.Delete, $"api/v1/equipos/{id}");
    public Task EliminarJuegoAsync(long id) => AccionAsync(HttpMethod.Delete, $"api/v1/admin/juegos/{id}");
    public Task EliminarFuenteAsync(long id) => AccionAsync(HttpMethod.Delete, $"api/v1/admin/fuentes/{id}");
    public Task InscribirEquipoAsync(long temporada, long equipo) => AccionAsync(HttpMethod.Put, $"api/v1/temporadas/{temporada}/equipos/{equipo}");
    public Task RetirarEquipoAsync(long temporada, long equipo) => AccionAsync(HttpMethod.Delete, $"api/v1/temporadas/{temporada}/equipos/{equipo}");

    private Task<T> GuardarCatalogoAsync<T>(string ruta, long id, object modelo) => id == 0
        ? EscribirAsync<T>(HttpMethod.Post, $"api/v1/{ruta}", modelo, default)
        : EscribirAsync<T>(HttpMethod.Put, $"api/v1/{ruta}/{id}", modelo, default);

    private async Task AccionAsync(HttpMethod metodo, string ruta)
    {
        using var solicitud = CrearSolicitud(metodo, ruta);
        using var respuesta = await EnviarAsync(solicitud, default);
    }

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
        using var respuesta = await EnviarAsync(solicitud, cancellationToken);
        return await respuesta.Content.ReadFromJsonAsync<List<T>>(cancellationToken) ?? new List<T>();
    }

    private async Task<T> EscribirAsync<T>(HttpMethod metodo, string url, object? cuerpo, CancellationToken cancellationToken)
    {
        using var solicitud = CrearSolicitud(metodo, url, cuerpo);
        using var respuesta = await EnviarAsync(solicitud, cancellationToken);
        return await respuesta.Content.ReadFromJsonAsync<T>(cancellationToken)
               ?? throw new InvalidOperationException("La API respondió sin datos.");
    }

    private async Task<HttpResponseMessage> EnviarAsync(HttpRequestMessage solicitud, CancellationToken cancellationToken)
    {
        var respuesta = await _http.SendAsync(solicitud, cancellationToken);
        if (respuesta.IsSuccessStatusCode)
            return respuesta;
        using (respuesta)
            throw new ApiException(respuesta.StatusCode, await respuesta.Content.ReadAsStringAsync(cancellationToken));
    }
}

public sealed class ApiException(HttpStatusCode statusCode, string detalle)
    : Exception($"Error {(int)statusCode}: {detalle}")
{
    public HttpStatusCode StatusCode { get; } = statusCode;
    public string Detalle { get; } = detalle;
}
