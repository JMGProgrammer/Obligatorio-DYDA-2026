# 4. Web Blazor

## 4.1 Responsabilidades

| Área | Puede | No puede |
| :---- | :---- | :---- |
| `Reporteros.Web` | Rutas, componentes, cliente HTTP tipado, estados UI | Acceder a MySQL, calcular tablas oficiales |

**Regla:** No se inyecta `ReporterosDbContext` en componentes Razor. Todo pasa por `ReporterosApiClient` / `HttpClient` tipado.

## 4.2 Cliente HTTP tipado

- `ReporterosApiClient` consume JSON por HTTP.
- URL base configurada mediante `Api:BaseUrl` en `appsettings.json` (sobrescribible por ambiente).
- `AuthorizationMessageHandler` adjunta el token Bearer por solicitud desde el circuito Blazor.
- Sesión persistida en `sessionStorage` protegido (alcance por pestaña).
- Respeta expiración del token y muestra errores HTTP traducidos.

## 4.3 Páginas implementadas

| Ruta | Recurso API | Descripción |
| :---- | :---- | :---- |
| `/` | Público | Inicio, hero, últimos resultados, noticias |
| `/partidos` | `GET /api/v1/partidos` | Listado de partidos filtrados |
| `/partidos/{id}` | `GET /api/v1/partidos/{id}` | Ficha completa del encuentro |
| `/clasificacion` | `GET /api/v1/temporadas/{id}/clasificacion` | Tabla de posiciones |
| `/competiciones` | `GET /api/v1/competiciones` | Catálogo de competiciones |
| `/competiciones/{id}` | `GET /api/v1/competiciones/{id}` | Ficha de competición |
| `/equipos` | `GET /api/v1/equipos` | Listado de equipos |
| `/equipos/{id}` | `GET /api/v1/equipos/{id}/perfil` | Ficha de equipo con palmarés |
| `/noticias` | `GET /api/v1/articulos` | Noticias publicadas |
| `/noticia/{slug}` | `GET /api/v1/articulos/{slug}` | Detalle de noticia |
| `/admin/*` | Endpoints protegidos `/api/v1/admin/*` | Administración (encuentros, resultados, competiciones, temporadas, equipos, juegos, noticias, fuentes, auditoría, usuarios) |

## 4.4 Autorización en Blazor

- Verifica `/api/v1/auth/me` antes de renderizar formularios administrativos.
- Ocultar navegación administrativa a visitantes es solo UX; la validación real ocurre en la API.
- Los formularios admin comprueban roles; la API continúa siendo la autoridad final mediante `[Authorize]`.

## 4.5 Servicios de Blazor

- `EditForm` + validación de UI en formularios admin, pero autorización y reglas residen en la API.
- Cada pantalla contempla estados: carga, vacío, error/red y éxito.
- Skeleton de carga no parpadeante; `prefers-reduced-motion` respetado.
- Tema oscuro con identidad visual oficial de REPORTEROS.

## 4.6 Componentes reutilizables

`ScoreStrip`, `LeadStory`, `HeadlineList`, `MatchGroup`, `StandingsWidget`, `SkeletonRows`, `SkeletonDetail`, `AssetResolver`.

## 4.7 Verificación

- `dotnet build Reporteros.sln --configuration Release` (0 errores, 0 advertencias).
- `dotnet format Reporteros.sln --verify-no-changes` (sin cambios pendientes).
- `dotnet test` en verde.
