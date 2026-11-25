using System.Security.Claims;

namespace Reporteros.Api.Controllers;

/// <summary>
/// Obtiene la identidad autenticada del token JWT. Nunca se confía en IDs enviados por el cliente.
/// </summary>
internal static class UsuarioActual
{
    public static long? ObtenerId(ClaimsPrincipal usuario)
    {
        var valor = usuario.FindFirstValue(ClaimTypes.NameIdentifier);
        return long.TryParse(valor, out var id) ? id : null;
    }
}
