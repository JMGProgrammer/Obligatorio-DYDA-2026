using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Reporteros.Web.Services;
using Reporteros.Web.Services.ApiClients;

namespace Reporteros.Web.Components;

public abstract class PaginaAdministrativa : ComponentBase
{
    [Inject] protected ReporterosApiClient Api { get; set; } = default!;
    [Inject] protected TokenStorage Tokens { get; set; } = default!;
    [Inject] private SesionStorage Sesion { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;

    protected bool AccesoConcedido { get; private set; }
    protected string? ErrorAcceso { get; private set; }
    protected bool Puede(params string[] roles) => Tokens.EstaAutenticado && roles.Contains(Tokens.Rol);

    protected async Task<bool> AutorizarAsync(params string[] roles)
    {
        try
        {
            await Sesion.RestaurarAsync();
            if (!Tokens.EstaAutenticado)
            {
                Nav.NavigateTo("/login");
                return false;
            }
            var verificado = await Api.GetCurrentUserAsync();
            AccesoConcedido = roles.Contains(verificado.Rol);
            if (!AccesoConcedido)
                Nav.NavigateTo("/");
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await Sesion.BorrarAsync();
            Nav.NavigateTo("/login");
        }
        catch (Exception ex) when (ex is JSException or ApiException or HttpRequestException or TaskCanceledException)
        {
            ErrorAcceso = ErroresApi.Describir(ex);
        }
        return AccesoConcedido;
    }
}
