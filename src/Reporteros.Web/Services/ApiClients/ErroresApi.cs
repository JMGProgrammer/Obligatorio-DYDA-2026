using System.Net;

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
        ApiException e when e.StatusCode == HttpStatusCode.Conflict =>
            "El recurso fue modificado por otro usuario. Recargue la página y reintente.",
        ApiException e when (int)e.StatusCode >= 500 =>
            "La API no está disponible en este momento. Intente más tarde.",
        HttpRequestException =>
            "No se pudo conectar con la API.",
        TaskCanceledException =>
            "La API no respondió a tiempo. Intente más tarde.",
        _ => "Ocurrió un error inesperado. Intente nuevamente."
    };
}
