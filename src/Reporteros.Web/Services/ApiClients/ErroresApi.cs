using System.Net;
using System.Text.Json;

namespace Reporteros.Web.Services.ApiClients;

/// <summary>
/// Traduce errores técnicos de HTTP a mensajes seguros para la interfaz.
/// </summary>
public static class ErroresApi
{
    public static string Describir(Exception ex) => ex switch
    {
        ApiException e when e.StatusCode == HttpStatusCode.Unauthorized =>
            "Su sesión no es válida o expiró. Ingrese nuevamente.",
        ApiException e when e.StatusCode == HttpStatusCode.Forbidden =>
            "No tiene permisos para realizar esta operación.",
        ApiException e when e.StatusCode == HttpStatusCode.NotFound =>
            "No se encontró el recurso solicitado.",
        ApiException e when e.StatusCode == HttpStatusCode.BadRequest || e.StatusCode == HttpStatusCode.Conflict =>
            LeerDetalle(e) ?? "Revisá los datos y volvé a intentar.",
        ApiException e when e.StatusCode == HttpStatusCode.TooManyRequests =>
            "Demasiados intentos. Esperá un minuto antes de volver a intentar.",
        ApiException e when (int)e.StatusCode >= 500 =>
            "La API no está disponible en este momento. Intente más tarde.",
        HttpRequestException =>
            "No se pudo conectar con la API.",
        TaskCanceledException =>
            "La API no respondió a tiempo. Intente más tarde.",
        _ => "Ocurrió un error inesperado. Intente nuevamente."
    };

    private static string? LeerDetalle(ApiException error)
    {
        try
        {
            using var json = JsonDocument.Parse(error.Detalle);
            foreach (var clave in new[] { "detail", "error" })
            {
                if (json.RootElement.TryGetProperty(clave, out var valor) && valor.ValueKind == JsonValueKind.String)
                    return valor.GetString();
            }
            if (json.RootElement.TryGetProperty("errors", out var campos) && campos.ValueKind == JsonValueKind.Object)
                return string.Join(" ", campos.EnumerateObject().Where(c => c.Value.ValueKind == JsonValueKind.Array)
                    .SelectMany(c => c.Value.EnumerateArray()).Where(v => v.ValueKind == JsonValueKind.String).Select(v => v.GetString()));
        }
        catch (JsonException) { }
        return null;
    }
}
