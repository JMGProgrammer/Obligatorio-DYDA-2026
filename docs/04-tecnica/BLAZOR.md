# BLAZOR | Aplicación web y consumo real de API

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> **Stack confirmado por el equipo:** ASP.NET Core Web API (C#) · MySQL · Blazor Web App (.NET) · Expo + React Native (Expo Go) vía HTTP/JSON.
> Estado: especificación de trabajo; validar exigencias específicas con la docencia.

## Modelo elegido
**Blazor Web App** con páginas `.razor`, componentes reutilizables y modo **Interactive Server**. La expresión coloquial «Blazor Pages» se implementa aquí como páginas de componentes; **no** se sustituye por ASP.NET Core Razor Pages `.cshtml`.

## Regla de separación
`Reporteros.Web` no referencia `Reporteros.Api`, no contiene `DbContext` ni cadenas de conexión a MySQL. Todas las lecturas/escrituras de información deportiva van a `Reporteros.Api` mediante clientes `HttpClient` tipados. La base URL se obtiene de `Api:BaseUrl`; nunca se codifica dentro de componentes.

## Componentes/rutas
| Ruta | Página `.razor` | Métodos de `ReporterosApiClient` |
|---|---|---|
| `/` | Home | `GetDeportesAsync`, `GetPartidosPorTemporadaAsync`, `GetTemporadasAsync`, `GetStandingsAsync`, `GetArticulosAsync` |
| `/partidos` · `/partidos/{id}` | Partidos · PartidoDetalle | `GetPartidosPorTemporadaAsync`, `GetPartidoPorIdAsync` |
| `/clasificacion` | Clasificacion | `GetTemporadasAsync`, `GetCompeticionesAsync`, `GetStandingsAsync` |
| `/competiciones` · `/competiciones/{id}` | Competiciones · CompeticionDetalle | `GetCompeticionesAsync`, `GetCompeticionPorIdAsync`, `GetTemporadasPorCompeticionAsync`, `GetPartidosPorTemporadaAsync`, `GetStandingsAsync` |
| `/equipos` · `/equipos/{id}` | Equipos · EquipoDetalle | `GetEquiposAsync`, `GetEquipoPerfilAsync` |
| `/noticias` · `/noticias/{slug}` | Noticias · NoticiaDetalle | `GetArticulosAsync`, `GetArticuloPorSlugAsync` |
| `/login` · `/registro` | Acceso y alta de visitantes | `LoginAsync`, `RegistrarAsync` |
| `/admin/catalogos` | Catálogos e inscripciones | Alta, edición, eliminación y asignación de equipos por API |
| `/admin/usuarios` | Cuentas | `GetUsuariosAsync`, `CrearUsuarioAsync`, `ActualizarUsuarioAsync` |
| `/admin/partidos/crear` · `/admin/partidos/resultado` | Agenda y resultados | Programación, cambios por versión, propuesta y corrección |
| `/admin/articulos/publicar` | Mesa editorial | Listado, borrador, revisión, publicación y archivo |

## Ejemplo orientativo de cliente tipado
```csharp
public sealed class MatchesApiClient(HttpClient http)
{
    public async Task<MatchSummaryDto?> GetAsync(long id, CancellationToken ct = default)
        => await http.GetFromJsonAsync<MatchSummaryDto>($"api/v1/matches/{id}", ct);
}
```
Registro orientativo en `Program.cs`:
```csharp
builder.Services.AddHttpClient<MatchesApiClient>(http =>
    http.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]!));
```
La configuración real incorpora timeouts, errores, auth y seguridad. Este ejemplo **no** implementa token forwarding ni autoriza por sí solo solicitudes.

## Interacción y estados
Cada página maneja `loading`, `empty`, `error` y `success`; red local cortada produce aviso y reintento accesible. Formularios utilizan `EditForm`, validación de presentación y DTO de API; nunca confían exclusivamente en validación de UI.

## Autenticación y Interactive Server
Interactive Server ejecuta los componentes en el servidor. Las pantallas administrativas consultan la identidad vigente con `/auth/me`, verifican el rol antes de renderizar y muestran solo las acciones autorizadas. El cliente adjunta el JWT desde la sesión protegida de la pestaña y la API comprueba nuevamente el acceso en cada operación.

## Reutilización UI
Componentes implementados: `ScoreStrip`, `LeadStory`, `HeadlineList`, `MatchGroup`, `StandingsWidget`, más el resolvedor estático `AssetResolver` para escudos, competiciones, disciplinas y portadas. No codificar resultados ni reglas del campeonato dentro de componentes.

## CSS y branding
Dark sports tech con azul noche, celeste, blanco y estados semánticos; variables en BRANDING.md. Objetivos: accesibilidad AA, 360px en móvil, foco visible, etiquetas y contrastes.

## Demostración evaluable
Cambiar resultado vía API y verificar que Blazor muestra la actualización al recargar; desconectar API y comprobar error, no fallback a MySQL. Probar un segundo cliente HTTP reutilizando endpoint.
