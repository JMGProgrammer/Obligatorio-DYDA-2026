# ENTREGA — REPORTEROS (Obligatorio DDM + DYDA 2026)

> **Proyecto integrador entre materias:** Desarrollo de Dispositivos Móviles (DDM) y Desarrollo de Aplicaciones (DYDA).  
> **Producto:** REPORTEROS — Centro de información deportiva uruguaya (fútbol, básquetbol y esports).  
> **Cliente móvil:** Expo + React Native que consume la misma API ASP.NET Core Web API del monorepo DYDA mediante HTTP/JSON.  
> **Estado:** defensa conjunta con los dos profesores; entrega domingo.  
> **Repositorio:** https://github.com/JMGProgrammer/Obligatorio-DYDA-2026.git (rama `main`; carpeta móvil `mobile/`).

---

## 1. Nombre del proyecto

**REPORTEROS Mobile** (cliente móvil del monorepo REPORTEROS).  
Nombre tentativo del proyecto: **REPORTEROS Mobile**.  
Lectura dual de la marca: *reporteros* + *teros* (ave nacional del Uruguay).

---

## 2. Localidad donde estudia

- [ ] Rosario
- [ ] Colonia

*(Marcar la correspondiente al momento de la entrega.)*

---

## 3. Integrantes del grupo y correo electrónico

| Integrante | Correo electrónico |
|---|---|
| Juan Meny | juanmeny@example.com *(reemplazar con correo real)* |
| Mateo Rilla | mateorilla@example.com *(reemplazar con correo real)* |
| Facundo Villalba | facundovillalba@example.com *(reemplazar con correo real)* |

Solo uno de los integrantes realiza la entrega del obligatorio.

---

## 4. Propuesta que se realiza

Una aplicación móvil desarrollada con **Expo Go + React Native** que funciona como cliente móvil del proyecto **REPORTEROS**, un centro de información deportiva uruguaya (fútbol, básquetbol y esports). La app consume la **misma API ASP.NET Core Web API** del monorepo existente (`Obligatorio-DYDA-2026`) mediante HTTP/JSON, permitiendo consultar noticias, partidos, equipos y competiciones desde el dispositivo móvil.

El cliente móvil **no accede directamente a MySQL**. Toda escritura, autorización, validación y regla de negocio reside detrás de la API. La API es el contrato estable entre materias (DDM y DYDA); Blazor y el móvil son consumidores de ese contrato.

---

## 5. Problema que busca resolver y público objetivo

### Problema

No existe una aplicación móvil nativa y accesible que centralice información deportiva uruguaya actualizada (fútbol, básquetbol LUB/LDA/DTA y esports) con consumo rápido desde el dispositivo. Los usuarios deben recurrir a navegadores web o redes sociales dispersas, sin una experiencia optimizada para móvil, sin notificaciones de resultados en vivo ni posibilidad de lectura offline.

### Público objetivo

- Hinchas y seguidores de deportes uruguayos (fútbol, básquetbol, esports).
- Público general interesado en noticias deportivas locales.
- Usuarios que desean consultar partidos, equipos y competiciones desde su celular con notificaciones push.

---

## 6. Funcionalidad principal de la aplicación móvil

Consulta de noticias deportivas, partidos, equipos y competiciones uruguayas mediante consumo de la API REST existente (HTTP/JSON), con autenticación JWT, lectura offline mediante almacenamiento local y notificaciones push de resultados en vivo.

Pantallas implementadas en el cliente móvil (`mobile/src/screens/`):

| Pantalla | Ruta / propósito | Datos de la API |
|---|---|---|
| Login | `/api/v1/auth/login` | Autenticación JWT, acceso de visitante/editor/admin |
| Registro | `/api/v1/auth/registro` | Alta de cuenta como visitante |
| Home | pública | Últimos resultados, próximos encuentros, accesos por disciplina |
| Noticias | `/api/v1/articulos` | Listado de artículos publicados (crónicas) |
| Detalle de noticia | `/api/v1/articulos/{slug}` | Cuerpo, autor, fecha, fuente |
| Torneos (competiciones) | `/api/v1/competiciones` | Catálogo de ligas por deporte |
| Detalle de torneo | competiciones/{id} | Ficha de competición y temporadas |
| Detalle de partido | `/api/v1/partidos/{id}` | Estado, marcador, fuente, actualización |
| Perfil | `/api/v1/auth/me` | Usuario del token autenticado |

Servicios HTTP (`mobile/src/services/`): `authService.ts` (login, registro, me, logout, token seguro), `deportesService.ts` (competiciones, temporadas, partidos por temporada, clasificación, detalle de partido), `articuloService.ts` (listar publicados, detalle por slug).

Capa de red (`mobile/src/api/`): `axios` con base URL configurable (`EXPO_PUBLIC_API_URL`, `10.0.2.2:5279` en Android emulador, `localhost:5279` en iOS), timeout 15 s, interceptor de request que inyecta `Bearer <token>` desde `expo-secure-store`, interceptor de response que limpia el token ante `401` y dispara logout.

Navegación (`mobile/src/navigation/AppNavigator.tsx`): `@react-navigation/native-stack` + `@react-navigation/bottom-tabs`. Stack público (Login, Registro) y pestañas privadas (Home, Noticias, Torneos, Perfil) más pantallas de detalle apiladas (ArticuloDetalle, PartidoDetalle, TorneoDetalle). `AuthProvider` (`mobile/src/context/AuthContext.tsx`) gestiona el estado de autenticación, verifica token al arranque y expone `login`, `registro`, `logout`, `checkAuth`.

Dependencias principales (`mobile/package.json`): `expo ~58.1.2`, `react-native 0.88.2`, `react 19.3.0`, `@react-navigation/native ^7.5.3`, `@react-navigation/native-stack ^7.21.2`, `@react-navigation/bottom-tabs ^7.22.1`, `axios ^1.22.0`, `expo-secure-store ^58.0.4`, `expo-status-bar ^58.0.6`, `react-native-safe-area-context ^5.11.1`, `react-native-screens ^4.31.0`, `@expo/vector-icons ^15.0.2`.

Configuración nativa (`mobile/app.json`): nombre `mobile`, slug `mobile`, versión `1.0.0`, orientación `portrait`, paquete Android `com.jemgprog.mobile`, tráfico claro habilitado para desarrollo (`expo-build-properties`), iconos y splash propios en `mobile/assets/`.

Tipado: TypeScript estricto (`tsconfig.json` extiende `expo/tsconfig.base`), DTOs en `mobile/src/types/index.ts` (`LoginRequestDTO`, `LoginResponseDTO`, `UsuarioInfoDTO`, `CompeticionReadDTO`, `PartidoReadDTO`, `TemporadaReadDTO`, `StandingsReadDTO`, `ArticuloReadDTO`, `AuthState`, `RootStackParamList`).

Assets y constantes: `mobile/src/constants/sportsAssets.ts` (logos de campeonatos y escudos de equipos), `mobile/src/components/ArticuloCard.tsx`.

---

## 7. Datos que se registran o consultan

- Noticias (título, contenido, imagen, deporte, fecha) → `GET /api/v1/articulos` y `/{slug}`.
- Partidos (equipos, marcador, fecha, estado) → `GET /api/v1/partidos`, `/{id}`, `/por-temporada/{id}`.
- Equipos (nombre, escudo, deporte, competición) → `GET /api/v1/equipos`, `/{id}/perfil`.
- Competiciones y temporadas → `GET /api/v1/competiciones`, `/api/v1/temporadas`.
- Usuarios (registro, inicio de sesión, roles: visitante, editor, admin, revisor) → `POST /api/v1/auth/login`, `/api/v1/auth/registro`, `GET /api/v1/auth/me`.
- Favoritos / noticias guardadas → almacenamiento local en el dispositivo (pendiente de completar en móvil; en web existe favoritos locales).

---

## 8. Funcionalidad propia del dispositivo planeada

- **Cámara:** captura de fotos para reportes o notas de usuario (pendiente de implementar).
- **Notificaciones push:** alertas de resultados en vivo y nuevas noticias (pendiente de implementar con `expo-notifications`).
- **Almacenamiento local (AsyncStorage / expo-secure-store):** lectura offline de noticias y partidos consultados previamente; `expo-secure-store` ya se usa para guardar el JWT.
- **Geolocalización:** opcional, para eventos deportivos cercanos (pendiente).

---

## 9. Uso de IA considerado

- Resúmenes automáticos de noticias largas.
- Recomendación personalizada de contenido según deporte o equipos favoritos del usuario.
- Clasificación automática de noticias por categoría (fútbol, básquetbol, esports).

*(Pendiente de implementar; no es parte del MVP evaluable.)*

---

## 10. URL del repositorio y rama

https://github.com/JMGProgrammer/Obligatorio-DYDA-2026.git  
Rama: `main`  
Carpeta del cliente móvil: `mobile/` (Expo + React Native)  
El cliente móvil **no forma parte de `Reporteros.sln`**; comparte exclusivamente el contrato HTTP/JSON con la API.

---

## 11. Contacto con cliente o referente

No definido / Por confirmar.

---

## 12. Arquitectura obligatoria (trabajo integrador DDM + DYDA)

```
Blazor Web App ──HTTP/JSON──▶ ASP.NET Core Web API ──▶ Servicios ──▶ Repositorios (EF Core) ──▶ MySQL
Expo / móvil         ───────HTTP/JSON─────────────▶ (mismo contrato)
```

**Regla esencial:** Blazor y el móvil **no consultan MySQL directamente**. Toda escritura, autorización, validación y regla de negocio reside detrás de la API. La API es el contrato estable entre materias; Blazor no replica reglas del servidor.

### Diagrama de secuencia móvil → API → MySQL

```
Expo / React Native   ASP.NET Core API    Servicios API     MySQL
      │                   │                   │             │
      │──GET /api/v1/partidos?fecha=...──▶   │             │
      │                   │──Consultar──▶    │             │
      │                   │                   │──Query──▶   │
      │                   │                   │             │
      │                   │◄──Registros──────│             │
      │                   │                   │──DTO───────│
      │                   │◄──200 JSON───────│             │
      │                   │                   │             │
```

### Responsabilidades por capa (según `docs/04-tecnica/ARCHITECTURE.md`)

| Área | Puede | No puede |
|---|---|---|
| `Api/Controllers` | HTTP, auth, mapeo DTO, status codes, OpenAPI | Concentrar reglas o SQL ad hoc |
| `Api/Services` | Casos de uso, validaciones y políticas de publicación | Componentes UI |
| `Api/Models` | Entidades, value objects e invariantes | Depender de Blazor |
| `Api/DTOs` | DTO públicos y esquemas de contrato | Exponer entidades persistentes / DbContext |
| `Api/Repositories` | Acceso a datos y consultas | Definir reglas de presentación |
| `Reporteros.Web` (Blazor) | Rutas, componentes, cliente HTTP tipado, estados UI | Acceder a MySQL, calcular tablas oficiales |
| `mobile/` (Expo + React Native) | UI React Native, estado local y consumo HTTP | Referenciar C# o acceder a MySQL |

### Módulos de dominio de la API

1. Catálogo: deportes, videojuegos, competiciones, temporadas, equipos.
2. Partidos: agenda, estados, participantes, marcadores, confirmación y correcciones.
3. Clasificaciones: cálculo según reglamento de cada modalidad.
4. Editorial: noticias, borradores, revisión, publicación y procedencia.
5. Usuarios: roles, autorización y sesiones.
6. Fuentes: origen, fecha, fiabilidad declarada y responsable de carga.
7. Auditoría: acciones sensibles y versiones.

---

## 13. Stack tecnológico completo

| Capa | Tecnología | Versión / nota |
|---|---|---|
| Backend API | ASP.NET Core Web API (C#) | .NET 10 (`global.json`), `ControllerBase` + `[ApiController]`, prefijo `/api/v1` |
| Base de datos | MySQL | Local (Aiven descartado); credenciales no versionadas |
| ORM | EF Core + Pomelo/MySqlConnector | Migraciones versionadas |
| Web | Blazor Web App (.NET) | Componentes Razor `.razor`, Interactive Server |
| Móvil | Expo + React Native | Expo SDK 58, React Native 0.88.2, validado en Expo Go |
| Comunicación | HTTP/JSON | Mismo contrato para Blazor y móvil; OpenAPI en `/openapi/v1.json` |
| Autenticación | JWT Bearer | `POST /api/v1/auth/login`, roles `visitante`, `editor`, `revisor`, `admin` |
| Almacenamiento móvil | expo-secure-store | Token JWT guardado de forma segura en el dispositivo |
| Navegación móvil | React Navigation | Stack + Bottom Tabs |
| Cliente HTTP móvil | axios | Base URL configurable, interceptor Bearer, manejo de 401 |
| Iconografía | @expo/vector-icons (Ionicons) | — |
| CI | GitHub Actions | Formato y compilación Release (`dotnet format --verify-no-changes`, `dotnet build --configuration Release`) |
| Versionado | `VERSION` + `CHANGELOG.md` | v0.1.0; hitos H0–H5 |

---

## 14. Contrato de la API (endpoints implementados)

Fuente de verdad: `/openapi/v1.json` en entorno de desarrollo.

| Método | Ruta | Acceso | Función |
|---|---|---|---|
| GET | `/health` | Público | Comprobación de vida |
| GET | `/api/v1/deportes` | Público | Disciplinas |
| GET | `/api/v1/competiciones` · `/{id}` | Público | Catálogo y ficha de competición |
| GET | `/api/v1/temporadas` | Público | Catálogo completo de temporadas |
| GET | `/api/v1/temporadas/por-competicion/{id}` | Público | Temporadas de una competición |
| GET | `/api/v1/temporadas/{id}` · `/{id}/equipos` | Público | Ficha de temporada y equipos inscritos |
| GET | `/api/v1/temporadas/{id}/clasificacion` | Público | Tabla de posiciones |
| GET | `/api/v1/equipos` · `/{id}/perfil` | Público | Catálogo de equipos y perfil |
| GET | `/api/v1/partidos?fecha=YYYY-MM-DD&deporteId=...` | Público | Agenda y resultados filtrados |
| GET | `/api/v1/partidos/{id}` · `/por-temporada/{id}` | Público | Ficha y fixture por temporada |
| GET | `/api/v1/articulos` · `/{slug}` | Público | Noticias publicadas |
| POST | `/api/v1/auth/login` | Público | Ingreso; devuelve JWT |
| POST | `/api/v1/auth/registro` | Público | Alta de cuenta como visitante |
| GET | `/api/v1/auth/me` | Bearer | Usuario del token |
| POST·PUT·DELETE | `/api/v1/competiciones`, `/api/v1/temporadas`, `/api/v1/equipos` | admin | CRUD de catálogos |
| PUT·DELETE | `/api/v1/temporadas/{id}/equipos/{equipoId}` | admin | Inscribir/retirar equipo |
| GET·POST·PUT·DELETE | `/api/v1/admin/usuarios` | admin | Usuarios y roles |
| GET·POST·PUT·DELETE | `/api/v1/admin/juegos` · `/api/v1/admin/fuentes` | GET: admin,editor,revisor · escrituras: admin | Referencias |
| POST | `/api/v1/partidos` | admin,editor | Programar encuentro |
| PUT·DELETE | `/api/v1/partidos/{id}` | admin | Reprogramar o cancelar pendiente |
| GET | `/api/v1/admin/partidos/por-temporada/{id}` | admin,editor,revisor | Marcadores y versiones (mesa) |
| PUT | `/api/v1/partidos/{id}/resultado` | admin,editor,revisor | Resultado provisional / confirmar y rectificar |
| GET | `/api/v1/admin/articulos` | admin,editor,revisor | Mesa editorial |
| POST | `/api/v1/admin/articulos` | admin,editor | Crear borrador |
| PUT | `/api/v1/admin/articulos/{id}` | admin,editor | Editar borrador |
| POST | `/api/v1/admin/articulos/{id}/revision?version=...` | admin,editor | Enviar a revisión |
| PUT | `/api/v1/admin/articulos/{id}/revision` | admin,revisor | Aprobar o rechazar nota ajena |
| POST | `/api/v1/admin/articulos/{id}/publish?version=...` | admin,revisor | Publicar nota aprobada |
| DELETE | `/api/v1/admin/articulos/{id}?version=...` | admin,revisor | Archivar nota |
| GET·PUT·POST | `/api/v1/simulacion/estado`, `/config`, `/avanzar`, `/generar-fixture/{id}` | Estado público; config/avance admin; fixture admin,editor | Simulación de demostración |

**Contratos generales:** respuestas `200/201/204`, `400`, `401`, `403`, `404`, `409`, `429`, `500`; `application/json`; `ProblemDetails`; fechas ISO-8601 UTC; camelCase; `version` entero monotónico para concurrencia optimista; estados de partido: `programado`, `en_juego`, `provisional`, `finalizado`, `publicado`, `aprobado`, `corregido`, `suspendido`, `cancelado`. Estados de noticia: `borrador` → `en_revision` → `aprobado` → `publicado`, con `rechazado` (motivo obligatorio) y `archivado`.

**Autenticación:** el autor de un artículo y el editor de un resultado se derivan del claim `NameIdentifier` del JWT; la API ignora cualquier ID enviado por el cliente. Rate limiting: máximo 9 solicitudes de auth por IP por minuto (`429` con `Retry-After`).

---

## 15. Base de datos (MySQL) — modelo relacional

Entidades clave (`docs/04-tecnica/DATABASE.md`): `deportes`, `juegos`, `competiciones`, `temporadas`, `equipos`, `equipos_temporada`, `partidos`, `eventos_partido`, `revisiones_resultado`, `fuentes`, `articulos`, `articulos_deporte`, `usuarios`, `registros_auditoria`, `EstadosSimulacion`.

Migraciones versionadas: `Inicial`, `SeedDatosPrueba`, `AddPasswordHash`, `SeedDatosPruebaAmpliado`, `AddSimulacionYEquipos2026` (tabla `EstadosSimulacion` + seed 2026). Total sembrado: 254 filas en 14 entidades (3 deportes, 30 equipos, 13 temporadas, 76 inscripciones, 54 partidos, 14 eventos, 5 revisiones, 15 noticias, auditoría).

Aplicar con: `cd src/Reporteros.Api && dotnet ef database update`.

Reglas relacionales críticas: equipo local ≠ visitante; puntuación no negativa; partido finalizado no cambia sin corrección justificada + autorización + versión + auditoría; `unique(slug)`; índices `(season_id, scheduled_at)`, `(status, published_at)`, `(competition_id, start_at)`; FK con `ON DELETE RESTRICT` cuando hay historial; `version` monotonía.

Reglas de negocio (`docs/02-requisitos/BUSINESS-RULES.md`): solo datos aprobados son públicos; corregir marcador publicado requiere rol autorizado + motivo + auditoría; ausencia de dato no se transforma en cero; desempates por competición/temporada; fútbol (3/1/0 puntos propuesto, no automático), básquetbol (puntos enteros, tiempos suplementarios solo con detalle), esports (BO1/BO3/BO5 asociado a videojuego). Flujo editorial: `draft` → `in_review` → `published` → `archived`, opcional `rejected` con comentario.

---

## 16. Frontend web (Blazor) — contexto de DYDA

Consume la API por HTTP mediante `ReporterosApiClient` (cliente HTTP tipado, `Api:BaseUrl`). No abre conexiones MySQL ni calcula tablas oficiales. Páginas implementadas: `/`, `/partidos`, `/partidos/{id}`, `/clasificacion`, `/competiciones`, `/competiciones/{id}`, `/equipos`, `/equipos/{id}`, `/noticias`, `/noticia/{slug}`, paneles `/admin/*` (encuentros, resultados/revisión, competiciones, temporadas, equipos, juegos, noticias, fuentes, auditoría, usuarios). Autenticación JWT en `sessionStorage` protegido, `AuthorizationMessageHandler` adjunta Bearer por solicitud.

---

## 17. Diseño e identidad visual

- Marca: **REPORTEROS**, descriptor *Centro de información deportiva uruguaya*. Wordmark REPORTEROS; isotipo de tero estilizado.
- Eslogan principal (propuesta): «El deporte uruguayo tiene quien lo cuente.»
- Paleta: `#0B1018` fondo, `#172334` panel, `#58B8F8` celeste, `#F5F8FC` texto, `#25CC93` en vivo, `#F26873` error, `#F0A25A` básquetbol, `#A395FF` esports.
- Tipografía: Sora (títulos/marca), Inter (interfaz y cifras tabulares), fallback system-ui.
- Tokens de diseño en `docs/03-diseno/DESIGN.md`: `SiteHeader`, `SportSwitcher`, `MatchCard`, `Scoreboard`, `CompetitionBadge`, `StandingsTable`, `NewsCard`, `FilterBar`, `SourceLabel`, `TeamAvatar`, `StatusPill`, `EmptyState`, `ErrorState`, `Skeleton`, `ModalConfirm`, `AdminGrid`, `AuditDiff`.
- Móvil: header reducido, menú accesible, filtros plegables, marcadores compactos, listas verticales, sin depender de hover, tablas con desplazamiento horizontal señalado, objetivos táctiles cómodos, fecha/hora en horario de Uruguay (`es-UY`).
- Accesibilidad objetivo: contraste WCAG AA, foco visible, landmarks, texto alternativo, botones con nombre accesible, no comunicar estados solo por color, respetar `prefers-reduced-motion`.

---

## 18. Roadmap e hitos (gestión)

| Hito | Contenido | Gate |
|---|---|---|
| H0 | Descubrimiento y aprobación (OVERVIEW, SCOPE, DECISIONS, requisitos) | Docente acepta recorte |
| H1 | Diseño y fundación (prototipo, MER, migraciones, repositorio, CI, auth) | App arranca en dos PCs con seed |
| H2 | Vertical deportiva completa (catálogos → fixture → borrador → aprobar resultado → consulta pública → clasificación → auditoría) | TC críticos de publicación pasan |
| H3 | Cobertura de tres disciplinas (fútbol, básquetbol, esports; formatos, filtros, series) | Demos coherentes de los tres deportes |
| H4 | Editorial e integración (noticias, fuentes, publicaciones, búsqueda P1, home completa responsive) | Flujo de noticia completo |
| H5 | Calidad y entrega (pruebas integrales, corrección de bugs, datos demo auditables, documentación final, ensayo de presentación) | Sin S1/S2, demo reproducible |

P0: esquema mínimo, login/permisos, competición/temporada/equipos, calendario, ficha encuentro, resultado y auditoría, clasificación, esports serie, noticia, home.  
P1: búsqueda, media, estadísticas detalladas, calidad de datos.  
P2: proveedores externos, vivo, perfiles y comunidad.

Estrategia obligatoria: **API-first** (DB + API antes que Web; móvil al final, reutilizando endpoints).

---

## 19. Instalación y ejecución local

### Backend (API ASP.NET Core)

Requisitos: .NET SDK 10 (`global.json`), Git, MySQL 8 o MariaDB local.

1. Clonar: `git clone https://github.com/JMGProgrammer/Obligatorio-DYDA-2026.git`
2. Configurar cadena de conexión (no commitear credenciales):
   - User Secrets: `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=reporteros;User=<USER>;Password=<PASS>;"` desde `src/Reporteros.Api`
   - O variable de entorno `ConnectionStrings__DefaultConnection`
   - O `appsettings.Development.json` local (ignorado por Git)
3. `dotnet tool restore` (instala `dotnet-ef`)
4. `dotnet restore Reporteros.sln`
5. `dotnet ef database update` (desde `src/Reporteros.Api`; crea tablas y aplica seed completo)
6. `dotnet run --project src/Reporteros.Api` → API en `http://localhost:5279` / `https://localhost:7045`
7. Comprobar: `curl http://localhost:5279/health`; OpenAPI en `/openapi/v1.json`

### Web (Blazor)

`dotnet run --project src/Reporteros.Web` → `http://localhost:5188` / `https://localhost:7189`. URL de la API vía `Api:BaseUrl` en `appsettings.json`.

### Cliente móvil (Expo + React Native)

Desde `mobile/`:
1. `npm install` (o `bun install` si hay `bun.lock`)
2. Configurar `EXPO_PUBLIC_API_URL` con la IP LAN de la PC donde corre la API (no `localhost` en celular físico; en emulador Android usar `10.0.2.2:5279`, ya configurado por defecto en `src/api/endpoints.ts`)
3. `npx expo start` (dev server, Expo Go)
4. `npx expo run:android` o `npx expo run:ios` si se requieren módulos nativos
5. `npx expo lint` y `npx tsc --noEmit` antes de declarar tarea terminada
6. Build en la nube: `npx expo-cli@latest eas build` (sin Xcode/Android Studio local)

Regla móvil: si `ios/` y `android/` no existen, se generan con CNG; nunca crearlos ni editarlos a mano. Configurar nativo en `app.json` y config plugins.

---

## 20. Verificación y calidad

Backend: `dotnet build`, `dotnet test`, `dotnet format Reporteros.sln --verify-no-changes`, `dotnet build Reporteros.sln --configuration Release`.  
Pruebas de contrato obligatorias por endpoint: happy path, validación, `401`, `403`, `404`, `409` y serialización; consultas vía HTTP, no directamente al servicio desde Blazor.  
Prueba de independencia: con API desplegada, consultar el mismo partido desde navegador y desde curl/Postman; deben coincidir ID, estado y marcador. Si se corrige el resultado desde admin, ambos reciben el nuevo valor.

Móvil: `npx expo lint`, `npx tsc --noEmit`, `npx expo-doctor` para diagnosticar dependencias y configuración.

---

## 21. Riesgos conocidos

- CORS afecta principalmente a clientes web de navegador, no suele impedir solicitudes nativas; no sustituye auth.
- El móvil necesita una URL accesible desde el dispositivo (no `localhost` del PC), certificados válidos y política de almacenamiento seguro de credenciales (`expo-secure-store`).
- Expo Go solo incluye módulos nativos bundled; tras agregar librería con código nativo se necesita development build (`expo run:android|ios` o `eas build --profile development`).
- La credencial histórica de Aiven quedó expuesta en el historial y debe rotarse; `appsettings.Development.json` con credenciales reales fue retirado del repositorio.
- No commitear `bin/`, `obj/`, `appsettings.Development.json` ni connection strings.

---

## 22. Criterio de éxito transversal

Una corrección autorizada de resultado realizada por la API actualiza la información que obtiene Blazor y que obtendrá un cliente móvil, sin duplicar consultas SQL, validaciones ni fórmulas de posiciones en cada frontend.

---

## 23. Nota de entrega

- Entrega el domingo; defensa conjunta con los profesores de DDM y DYDA.
- Solo uno de los integrantes realiza la entrega del obligatorio.
- Correos de integrantes: reemplazar los placeholders de la tabla del punto 3 con los reales antes de entregar.

---

*Documento generado a partir del monorepo `Obligatorio-DYDA-2026` (README.md, AGENTS.md, CHANGELOG.md, VERSION, docs/) y del archivo de requisitos de DDM `ENTREGA_OBLIGATORIO_DDM_2026.md`. Última actualización: 2026-12-11.*
