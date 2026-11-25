using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Reporteros.Web.DTOs;

namespace Reporteros.Web.Services;

/// <summary>
/// Persiste la sesión en sessionStorage cifrado del navegador, con el mismo
/// alcance por pestaña que el circuito Blazor Server.
/// </summary>
public sealed class SesionStorage(ProtectedSessionStorage session, TokenStorage tokens)
{
    private const string Clave = "reporteros.sesion";

    public async Task GuardarAsync(LoginResponseDTO respuesta)
    {
        tokens.Establecer(
            respuesta.Token,
            respuesta.Usuario.Rol,
            respuesta.Usuario.NombreMostrado,
            respuesta.Usuario.Id,
            respuesta.ExpiraEn);

        await session.SetAsync(Clave, new DatosSesion
        {
            Token = respuesta.Token,
            Rol = respuesta.Usuario.Rol,
            Nombre = respuesta.Usuario.NombreMostrado,
            Id = respuesta.Usuario.Id,
            ExpiraEn = respuesta.ExpiraEn
        });
    }

    public async Task RestaurarAsync()
    {
        var resultado = await session.GetAsync<DatosSesion>(Clave);
        if (!resultado.Success || resultado.Value is null)
            return;

        var datos = resultado.Value;
        if (datos.ExpiraEn <= DateTime.UtcNow)
        {
            await BorrarAsync();
            return;
        }

        tokens.Establecer(datos.Token, datos.Rol, datos.Nombre, datos.Id, datos.ExpiraEn);
    }

    public async Task BorrarAsync()
    {
        tokens.Limpiar();
        await session.DeleteAsync(Clave);
    }

    private sealed class DatosSesion
    {
        public string Token { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public long Id { get; set; }
        public DateTime ExpiraEn { get; set; }
    }
}
