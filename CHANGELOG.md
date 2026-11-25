# CHANGELOG — Registro de cambios del proyecto

> **REPORTEROS · Proyecto obligatorio · Equipo:** Juan Meny, Mateo Rilla y Facundo Villalba.  
> **Estado:** Iteración **W3 cerrada** (API-first A0–A4 + Web W1–W3 completados). **Confirmado:** ASP.NET Core Web API y Blazor Web App sobre .NET 10; MySQL local (Aiven descartado); auth JWT; verticales de deportes, competiciones, partidos, clasificaciones y noticias. **Pendiente:** W4 (evidencia cliente HTTP independiente / móvil Expo + React Native) y W5 (tests integrales, documentación final y demo).

## Convenciones
- Formato inspirado en Keep a Changelog; versionado por hitos **H0–H5** de [ROADMAP](docs/06-gestion/ROADMAP.md) en lugar de versiones de software: no hay liberaciones todavía.
- Una entrada por gate de hito cerrado o cambio significativo; nunca un registro por commit ni por archivo. La historia fina vive en Git.
- Categorías: **Añadido**, **Cambiado**, **Corregido**, **Eliminado**. La fecha de la entrada es la del cierre real (commit o gate), nunca estimada.

## [No liberado]

### Añadido — 2026-11-25
- Seed ampliado con 213 filas nuevas mediante la migración `SeedDatosPruebaAmpliado`: 30 equipos, 13 temporadas, 76 inscripciones, 54 partidos, 14 eventos, 5 revisiones, 15 noticias y auditoría. No modifica ni borra los registros ya sembrados.
- El dataset cubre los tres deportes, todos los estados de partido y noticia, correcciones con antes/después, caso BO3 2-1 y caso inválido 3-1.
- Endpoint `GET /api/v1/temporadas` y filtros de temporada dinámicos en portada, partidos, clasificación y publicación de resultados; se eliminaron los IDs `1..4` hardcodeados.

### Corregido — 2026-11-25
- Se retiró del repositorio `appsettings.Development.json` de la API, que contenía credenciales reales de Aiven, y se agregó una plantilla sin secretos. **La credencial expuesta debe rotarse en el proveedor.**
- `Jwt:Key` pasa a ser obligatoria fuera de Development; la API y el login usan la misma configuración.
- La API deriva el autor de artículos y el editor de resultados del JWT; se eliminaron `AutorUsuarioId` y el parámetro `editorId` del contrato.
- La Web adjunta el Bearer por solicitud desde el circuito Blazor, persiste la sesión en `sessionStorage` protegido, respeta la expiración y muestra errores HTTP traducidos.
- Se normalizaron fin de línea y BOM, se fijó `eol=lf` en `.gitattributes` y se ordenaron los usings: `dotnet format --verify-no-changes` vuelve a pasar.
- Se actualizó el contrato HTTP documentado, el README y los ADR para reflejar el estado real de API, auth y persistencia.

Pendientes: W4 (cliente HTTP independiente / móvil Expo) y W5 (tests, documentación final y demo).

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
