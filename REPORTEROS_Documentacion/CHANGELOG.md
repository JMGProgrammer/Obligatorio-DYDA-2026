# CHANGELOG — Registro de cambios del proyecto

> **REPORTEROS · Proyecto obligatorio · Equipo:** Juan Meny, Mateo Rilla y Facundo Villalba.  
> **Estado:** W3 y la evidencia HTTP de W4 verificadas. **Confirmado:** ASP.NET Core Web API y Blazor Web App sobre .NET 10, MySQL local, auth JWT y verticales de deportes, competiciones, partidos, clasificaciones, noticias y equipos. **Pendiente:** W5 (pruebas Blazor en vivo, checklist manual de MySQL, documentación final y demo) y cliente Expo + React Native.

## Convenciones
- Formato inspirado en Keep a Changelog; versionado por hitos **H0–H5** de [ROADMAP](docs/06-gestion/ROADMAP.md) en lugar de versiones de software: no hay liberaciones todavía.
- Una entrada por gate de hito cerrado o cambio significativo; nunca un registro por commit ni por archivo. La historia fina vive en Git.
- Categorías: **Añadido**, **Cambiado**, **Corregido**, **Eliminado**. La fecha de la entrada es la del cierre real (commit o gate), nunca estimada.

## [No liberado]

### Corregido - v0.1.0 - 2026-12-07
- La mesa separa borrador, revisión, rechazo con motivo, aprobación, publicación y archivo. Los cambios quedan versionados y auditados.
- El administrador gestiona cuentas, catálogos e inscripciones. Los editores pueden programar encuentros y enviar marcadores provisionales. Revisores y administradores confirman o rectifican resultados.
- La API valida inscripciones, estados, duplicados, marcadores y versiones. La clasificación aplica los puntos de cada temporada y excluye marcadores BO inválidos.
- Se agregó una migración aditiva para el estado de cuentas y la versión editorial. La verificación en MySQL aislado conservó los registros existentes.

### Cambiado - 2026-12-07
- Se renovaron la navegación y las secciones públicas con la paleta oscura de REPORTEROS. La portada y el centro de partidos incorporan selección de encuentros, filtros por fecha y estado, favoritos locales, búsqueda de contenidos y espacios publicitarios adaptables.
- La web usa el nuevo logo de REPORTEROS en la cabecera y el pie, con versiones optimizadas para la web y nuevos iconos de navegador y pantalla de inicio.

### Verificado - 2026-12-07
- W4 cuenta con evidencia HTTP de los siete casos. La prueba de reversión de auditoría usa Kestrel y una base SQLite temporal. La revisión de Blazor en vivo queda en W5.

### Cambiado - 2026-12-07
- Se documentó la simulación como extra de demostración fuera del MVP requerido. El flujo editorial manual sigue siendo el recorrido evaluable.

### Añadido - 2026-12-07
- Simulación en vivo del calendario: `EstadoSimulacion` (singleton), `SimulationHostedService` con tick configurable (`Simulacion` en `appsettings.json`: intervalo, velocidad, suspensión y publicación automática), generador de fixtures round-robin y generador de noticias. Endpoint `GET/PUT /api/v1/simulacion/estado|config`, `POST /api/v1/simulacion/avanzar` y `POST /api/v1/simulacion/generar-fixture/{temporadaId}`, con panel `/admin/simulacion` y tests de dominio e integración.
- Escudos y assets de equipos 2026, con sus filas de seed (13 clubes nuevos que completan los 16 de Primera y los 12 de LUB, más 14 inscripciones) y metadatos de licencias.
- Migración `AddSimulacionYEquipos2026`, que crea `EstadosSimulacion` e inserta ese seed; sin ella `dotnet ef database update` dejaba la API sin tabla de simulación.

### Añadido - 2026-12-02
- Esqueletos de carga en todas las páginas con estado `cargando` (portada, resultados, clasificación, competiciones, equipos, noticias, fichas de partido/competición/equipo/noticia y paneles admin): componentes `SkeletonRows` y `SkeletonDetail` con shimmer animado, `prefers-reduced-motion` y `role="status"` para accesibilidad. Se reemplazaron las barras de texto "Cargando...".

### Cambiado - 2026-12-02
- Las temporadas finalizadas quedaron ocultas para los usuarios no admin en portada, resultados, clasificación, ficha de competición y ficha de equipo; la etiqueta "(Finalizada)" se muestra solo para administradores.
- Escala visual ampliada: base de 17px y escudos/íconos más grandes en filas, tablas, directorios y fichas, con reglas responsive para pantallas chicas.
- `SesionStorage.RestaurarAsync` quedó idempotente por circuito y todas las páginas (públicas y admin) esperan la sesión antes de evaluar el rol: un admin que recarga ya no ve la vista filtrada ni rebota a /login.

### Añadido - 2026-11-25
- Seed ampliado con 213 filas nuevas mediante la migración `SeedDatosPruebaAmpliado`: 30 equipos, 13 temporadas, 76 inscripciones, 54 partidos, 14 eventos, 5 revisiones, 15 noticias y auditoría. No modifica ni borra los registros ya sembrados.
- El dataset cubre los tres deportes, todos los estados de partido y noticia, correcciones con antes/después, caso BO3 2-1 y caso inválido 3-1.
- Endpoint `GET /api/v1/temporadas` y filtros de temporada dinámicos en portada, partidos, clasificación y publicación de resultados; se eliminaron los IDs `1..4` hardcodeados.
- Kit visual completo (marca, escudos de 30 equipos, identidades de 9 competiciones, portadas de noticias, fondos y placeholders), con metadatos de licencias y sincronización en `wwwroot/assets/`.
- Endpoint `GET /api/v1/equipos/{id}/perfil` con temporadas, historial de partidos y palmarés calculado a partir de la clasificación oficial.
- Directorio `/equipos`, ficha `/equipos/{id}` y ficha `/competiciones/{id}`, con enlaces cruzados desde portada, partidos, clasificación y noticias.
- `AssetResolver` para escudos, competiciones, disciplinas y portadas, con placeholders por disciplina.

### Corregido — 2026-11-25
- Se retiró del repositorio `appsettings.Development.json` de la API, que contenía credenciales reales de Aiven, y se agregó una plantilla sin secretos. **La credencial expuesta debe rotarse en el proveedor.**
- `Jwt:Key` pasa a ser obligatoria fuera de Development; la API y el login usan la misma configuración.
- La API deriva el autor de artículos y el editor de resultados del JWT; se eliminaron `AutorUsuarioId` y el parámetro `editorId` del contrato.
- La Web adjunta el Bearer por solicitud desde el circuito Blazor, persiste la sesión en `sessionStorage` protegido, respeta la expiración y muestra errores HTTP traducidos.
- Se normalizaron fin de línea y BOM, se fijó `eol=lf` en `.gitattributes` y se ordenaron los usings: `dotnet format --verify-no-changes` vuelve a pasar.
- Se actualizó el contrato HTTP documentado, el README y los ADR para reflejar el estado real de API, auth y persistencia.
- La clasificación tiene desempate determinista y los títulos solo se otorgan al líder con puntos positivos en temporadas finalizadas.
- Las etiquetas de estado de partido cubren también `publicado`, `provisional`, `en_juego`, `suspendido` y `cancelado`; la ficha de equipo usa la misma definición de partido válido que la clasificación.

Pendientes: pruebas Blazor en vivo (`TC-API-01` y `TC-API-02`), checklist manual de CRUD contra MySQL, documentación final, demo y cliente Expo.

### Añadido - 2026-12-11
- Política CORS `ReporterosClientes` en `Program.cs` con orígenes explícitos (`Cors:OrígenesPermitidos`), valores por defecto para Blazor en desarrollo y failsafe de lista vacía en producción; pruebas de contrato de CORS (preflight con origen permitido y ausencia de cabecera con origen no permitido).

### Corregido - 2026-12-11
- Documentación de seguridad: detalle de orígenes CORS permitidos (desarrollo/producción) y plan de rotación de credenciales de base de datos (entorno MySQL local; referencia histórica a Aiven en Git hasta `09d96ca`, el archivo ya no se versiona).

## [v1.0.0] - 2026-12-11
### Liberado
- Primera liberación formal de REPORTEROS (Obligatorio DYDA 2026).
- Stack: ASP.NET Core Web API (.NET 10) + Blazor Web App + cliente móvil Expo + React Native, MySQL local vía EF Core.
- API: auth JWT (`POST /api/v1/auth/login`, `GET /api/v1/auth/me`), roles `admin`/`editor`/`revisor`/`visitante`, CORS explícito (política `ReporterosClientes` con orígenes permitidos en `Cors:OrígenesPermitidos`), pruebas de contrato (30/30 pruebas verdes: happy path, 401, 403, 404, 409, CORS), migraciones y seed aplicados en MySQL local.
- Web Blazor: portada, competiciones, partidos, clasificación, noticias, equipos, panel administrativo, autenticación JWT persistida en `sessionStorage`.
- Móvil (Expo/React Native): login, registro, home, noticias, partidos, torneos, perfiles, endpoints centralizados en `mobile/src/api/endpoints.ts`.
- VERSION: v1.0.0

## [No liberado]

## W3 — Noticias, fichas y clasificaciones · 2026-11-16
### Añadido
- Endpoint `GET /api/v1/partidos/{id}` en API (`PartidosController`, `IPartidoService`, `PartidoService`) y método `GetPartidoPorIdAsync` en `ReporterosApiClient`.
- Página Blazor `PartidoDetalle.razor` (`/partidos/{id}`) con ficha completa del encuentro y enlace desde `Partidos.razor`.
- Vertical de noticias (`ArticulosController`, `Noticias.razor`, `NoticiaDetalle.razor`) y clasificaciones por temporada (`StandingsController`, `Clasificacion.razor`).

## W1–W2 — Blazor Web + Auth JWT + Admin · 2026-11-16
### Añadido
- Consumo de API desde Blazor (`Deportes`, `Competiciones`, `Partidos`).
- Autenticación JWT (`AuthController`, `TokenStorage`, `AuthorizationMessageHandler`), login/logout en Blazor y protección de formularios administrativos (crear competición, crear partido, publicar resultado).

### Añadido
- Monorepo con solución clásica `Reporteros.sln`, API ASP.NET Core y Blazor Web App en modo Interactive Server.
- SDK .NET 10 fijado mediante `global.json`, reglas compartidas en `.editorconfig` y CI para formato y compilación Release.
- Endpoint operativo `GET /health` y cliente HTTP tipado de Blazor configurado mediante `Api:BaseUrl`.
- Reserva `mobile/` para Expo + React Native, a implementar en la última etapa.

### Cambiado
- Arquitectura simplificada a dos proyectos .NET, registrada en ADR-019; los límites internos de API se organizan por carpetas.
- Tecnología móvil cerrada como Expo + React Native mediante ADR-020.
- Documentación técnica y README alineados con la estructura real del repositorio.

### Eliminado
- Código demostrativo Weather/Counter generado por las plantillas .NET.
- Script de scaffolding de un solo uso, reemplazado por la base versionada y reproducible del repositorio.

## H0 — Documentación inicial · 2026-10-30
### Añadido
- Estructura documental `docs/` con siete áreas y 27 documentos indexados en README.
- Producto: visión y propuesta de valor, alcance con MVP propuesto (M01–M10), interesados, escenarios e historias de usuario con criterios de aceptación.
- Requisitos: RF-01–RF-24 y RNF-01–RNF-11 con prioridades, reglas de coherencia y trazabilidad a HU/TC.
- Técnica: arquitectura, modelo relacional lógico preliminar, contratos HTTP propuestos, fuentes de datos y análisis de seguridad.
- Calidad: plan de pruebas (funcionales, seguridad y aceptación) y requisitos no funcionales con Definition of Done.
- Gestión: roadmap por hitos H0–H5, flujo de trabajo del equipo, registro de riesgos y decisiones ADR-001–ADR-015.
- Identidad: manual operativo de marca, documento maestro consolidado y insignia del proyecto (`assets/Reporteros-banner.png`).
- Licencia del repositorio y README con índice de la documentación.

### Cambiado
- Se consolida la documentación previa del equipo en la estructura por áreas; identidad y producto permanecen en [MASTER-BRANDING-Y-PRODUCTO](docs/07-identidad/MASTER-BRANDING-Y-PRODUCTO.md).

### Notas
- Las decisiones vigentes y pendientes se mantienen en [DECISIONS](docs/06-gestion/DECISIONS.md).
