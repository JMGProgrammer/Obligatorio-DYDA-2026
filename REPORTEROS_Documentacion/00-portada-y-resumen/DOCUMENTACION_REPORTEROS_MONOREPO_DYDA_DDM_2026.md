# DOCUMENTACIÓN — REPORTEROS (Monorepo DYDA + Cliente Móvil DDM)

> **Producto:** REPORTEROS — Centro de información deportiva uruguaya (fútbol, básquetbol y esports).  
> **Materias integradas:** Diseño y Desarrollo de Aplicaciones (DYDA) + Desarrollo de Dispositivos Móviles (DDM).  
> **Repositorio:** https://github.com/JMGProgrammer/Obligatorio-DYDA-2026.git (rama `main`).  
> **Cliente móvil:** carpeta `mobile/` (Expo + React Native).  
> **Equipo:** Juan Meny · Mateo Rilla · Facundo Villalba.

| Integrante | Correo electrónico |
|---|---|
| Juan Meny | juanmeny.contact@gmail.com |
| Mateo Rilla | mateorilladeleon@gmail.com |
| Facundo Villalba | facu01game@gmail.com |  
> **Última actualización:** 2026-12-11.

---

## 1. Decisión de diseño y arquitectura

### 1.1 Contexto académico

El proyecto nace como obligatorio de la materia **DYDA** (Diseño y Desarrollo de Aplicaciones), pero el obligatorio de **DDM** (Desarrollo de Dispositivos Móviles) usa la misma API. El equipo decidió unificar ambas entregas en un solo monorepo para defenderlo ante los dos profesores de cada materia en una sola instancia.

### 1.2 Principio rector: API-first y API como contrato estable

```
Blazor Web App ──HTTP/JSON──▶ ASP.NET Core Web API ──▶ Servicios ──▶ Repositorios (EF Core) ──▶ MySQL
Expo / móvil         ───────HTTP/JSON─────────────▶ (mismo contrato)
```

**Regla esencial:** Blazor y el móvil **no consultan MySQL directamente**. Toda escritura, autorización, validación y regla de negocio reside detrás de la API. La API es el contrato estable entre materias; Blazor no replica reglas del servidor y el móvil tampoco.

### 1.3 Jerarquía de capas (orden de exposición en este documento)

1. **API ASP.NET Core** — dueña del negocio, permisos, reglas de publicación y reportes; gestiona MySQL desde infraestructura.
2. **Web Blazor** — consumidor de la API por HTTP; componentes Razor `.razor`; no abre conexiones MySQL ni calcula tablas oficiales.
3. **Cliente móvil Expo + React Native** — consumidor de la misma API por HTTP/JSON; UI móvil, estado local y consumo HTTP; no referencia C# ni accede a MySQL.

### 1.4 Módulos de dominio de la API

1. Catálogo: deportes, videojuegos, competiciones, temporadas, equipos.
2. Partidos: agenda, estados, participantes, marcadores, confirmación y correcciones.
3. Clasificaciones: cálculo según reglamento de cada modalidad.
4. Editorial: noticias, borradores, revisión, publicación y procedencia.
5. Usuarios: roles, autorización y sesiones.
6. Fuentes: origen, fecha, fiabilidad declarada y responsable de carga.
7. Auditoría: acciones sensibles y versiones.

---

## 2. Stack tecnológico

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
| CI | GitHub Actions | Formato y compilación Release |
| Versionado | `VERSION` + `CHANGELOG.md` | v0.1.0; hitos H0–H5 |

---

## 3. API ASP.NET Core (capa 1)

### 3.1 Responsabilidades (según `docs/04-tecnica/ARCHITECTURE.md`)

| Área | Puede | No puede |
|---|---|---|
| `Api/Controllers` | HTTP, auth, mapeo DTO, status codes, OpenAPI | Concentrar reglas o SQL ad hoc |
| `Api/Services` | Casos de uso, validaciones y políticas de publicación | Componentes UI |
| `Api/Models` | Entidades, value objects e invariantes | Depender de Blazor |
| `Api/DTOs` | DTO públicos y esquemas de contrato | Exponer entidades persistentes / DbContext |
| `Api/Repositories` | Acceso a datos y consultas | Definir reglas de presentación |

### 3.2 Endpoints implementados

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

### 3.3 Contratos generales

- Respuestas `200/201/204`, `400`, `401`, `403`, `404`, `409`, `429`, `500`.
- `application/json` en respuestas normales; `ProblemDetails` para errores.
- Fechas ISO-8601 UTC; no texto ambiguo.
- camelCase; DTO estables sin entidades EF ni hashes.
- `version` entero monotónico para concurrencia optimista.
- Estados de partido: `programado`, `en_juego`, `provisional`, `finalizado`, `publicado`, `aprobado`, `corregido`, `suspendido`, `cancelado`.
- Estados de noticia: `borrador` → `en_revision` → `aprobado` → `publicado`, con `rechazado` (motivo obligatorio) y `archivado`.

### 3.4 Autenticación y autorización

- JWT Bearer emitido en `POST /api/v1/auth/login`; valida firma, issuer, audience y expiración.
- Roles en minúsculas: `visitante`, `editor`, `revisor`, `admin`.
- El autor de un artículo y el editor de un resultado se derivan del claim `NameIdentifier` del JWT; la API ignora cualquier ID enviado por el cliente.
- Rate limiting: máximo 9 solicitudes de auth por IP por minuto (`429` con `Retry-After`).
- `401` cuando falta autenticación; `403` cuando existe identidad pero falta permiso.

### 3.5 Ejemplo de request

```http
PUT /api/v1/partidos/42/resultado
Content-Type: application/json
Authorization: Bearer <token>

{"puntosLocal":2,"puntosVisitante":1,"estado":"finalizado","version":3,"motivo":"Acta revisada"}
```

### 3.6 Pruebas de contrato obligatorias

Por cada endpoint: happy path, validación, `401`, `403`, `404`, `409` y serialización. Consultas vía HTTP, no directamente al servicio desde Blazor.

---

## 4. Web Blazor (capa 2)

### 4.1 Responsabilidades

| Área | Puede | No puede |
|---|---|---|
| `Reporteros.Web` | Rutas, componentes, cliente HTTP tipado, estados UI | Acceder a MySQL, calcular tablas oficiales |

### 4.2 Cliente HTTP tipado

- `ReporterosApiClient` consume JSON por HTTP.
- URL base configurada mediante `Api:BaseUrl` en `appsettings.json` (sobrescribible por ambiente).
- `AuthorizationMessageHandler` adjunta el token Bearer por solicitud desde el circuito Blazor.
- Sesión persistida en `sessionStorage` protegido (alcance por pestaña).
- Respeta expiración del token y muestra errores HTTP traducidos.

### 4.3 Páginas implementadas

| Ruta | Recurso API | Descripción |
|---|---|---|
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

### 4.4 Autorización en Blazor

- Verifica `/api/v1/auth/me` antes de renderizar formularios administrativos.
- Ocultar navegación administrativa a visitantes es solo UX; la validación real ocurre en la API.
- No se inyecta `ReporterosDbContext` en componentes Razor.

### 4.5 Servicios de Blazor

- `EditForm` + validación de UI en formularios admin, pero autorización y reglas residen en la API.
- Cada pantalla contempla estados: carga, vacío, error/red y éxito.
- Skeleton de carga no parpadeante; `prefers-reduced-motion` respetado.

---

## 5. Cliente móvil Expo + React Native (capa 3 — detalle curso DDM)

### 5.1 Vista general del proyecto

- Carpeta: `mobile/` (no forma parte de `Reporteros.sln`; comparte exclusivamente el contrato HTTP/JSON).
- Stack: Expo SDK 58, React Native 0.88.2, React 19.3.0, TypeScript estricto.
- Validado en desarrollo con Expo Go.
- Estado: implementado y funcional para consulta pública y autenticación.

### 5.2 Estructura de directorios

```
mobile/
├── App.tsx                  # Punto de entrada: SafeAreaProvider + AuthProvider + AppNavigator
├── app.json                 # Configuración Expo (nombre, slug, versión, íconos, plugins)
├── package.json             # Dependencias y scripts
├── tsconfig.json            # TypeScript estricto (extiende expo/tsconfig.base)
├── .gitignore               # node_modules, .expo, ios/, android/, etc.
├── assets/                  # Íconos, splash, imágenes estáticas
├── src/
│   ├── api/
│   │   ├── endpoints.ts     # Base URL y rutas de endpoints
│   │   └── index.ts         # Instancia axios, interceptores, SecureStore
│   ├── components/
│   │   └── ArticuloCard.tsx # Tarjeta de noticia reutilizable
│   ├── constants/
│   │   └── sportsAssets.ts  # Logos de campeonatos y escudos de equipos
│   ├── context/
│   │   └── AuthContext.tsx  # Proveedor de autenticación (login, registro, logout, checkAuth)
│   ├── navigation/
│   │   └── AppNavigator.tsx # Stack + Bottom Tabs (públicas y privadas)
│   ├── screens/
│   │   ├── HomeScreen.tsx
│   │   ├── LoginScreen.tsx
│   │   ├── RegistroScreen.tsx
│   │   ├── NoticiasScreen.tsx
│   │   ├── ArticuloDetalleScreen.tsx
│   │   ├── PartidoDetalleScreen.tsx
│   │   ├── TorneosScreen.tsx
│   │   ├── TorneoDetalleScreen.tsx
│   │   └── PerfilScreen.tsx
│   ├── services/
│   │   ├── authService.ts
│   │   ├── deportesService.ts
│   │   └── articuloService.ts
│   └── types/
│       └── index.ts         # DTOs y tipos TypeScript
```

### 5.3 Configuración nativa (`app.json`)

```json
{
  "expo": {
    "name": "mobile",
    "slug": "mobile",
    "version": "1.0.0",
    "orientation": "portrait",
    "icon": "./assets/icon.png",
    "userInterfaceStyle": "light",
    "ios": { "supportsTablet": true },
    "android": {
      "adaptiveIcon": {
        "backgroundColor": "#E6F4FE",
        "foregroundImage": "./assets/android-icon-foreground.png",
        "backgroundImage": "./assets/android-icon-background.png",
        "monochromeImage": "./assets/android-icon-monochrome.png"
      },
      "package": "com.jemgprog.mobile"
    },
    "web": { "favicon": "./assets/favicon.png" },
    "plugins": [
      ["expo-build-properties", { "android": { "usesCleartextTraffic": true } }]
    ]
  }
}
```

- `usesCleartextTraffic: true` permite HTTP en desarrollo (emulador Android).
- Si `ios/` y `android/` no existen, se generan con CNG; nunca crear ni editar a mano.

### 5.4 Dependencias principales (`package.json`)

- `expo ~58.1.2`, `react-native 0.88.2`, `react 19.3.0`
- `@react-navigation/native ^7.5.3`, `@react-navigation/native-stack ^7.21.2`, `@react-navigation/bottom-tabs ^7.22.1`
- `axios ^1.22.0`
- `expo-secure-store ^58.0.4` (almacenamiento seguro del JWT)
- `expo-status-bar ~58.0.6`
- `react-native-safe-area-context ^5.11.1`, `react-native-screens ^4.31.0`
- `@expo/vector-icons ^15.0.2`
- TypeScript `^7.0.2` (dev)

Scripts: `start`, `android`, `ios`, `web`.

### 5.5 Capa de red (`src/api/`)

#### `endpoints.ts`

- `API_BASE_URL`: usa `EXPO_PUBLIC_API_URL` o, por defecto, `http://10.0.2.2:5279` en Android emulador y `http://localhost:5279` en iOS.
- `ENDPOINTS.auth`: `login`, `registro`, `me`.
- `ENDPOINTS.articulos`: `listar`, `detalle(slug)`.

> En celular físico definir `EXPO_PUBLIC_API_URL` con la IP LAN de la PC. `0.0.0.0` es dirección de escucha del servidor, no destino del cliente.

#### `index.ts` (axios + SecureStore)

- Instancia axios con `baseURL`, timeout 15 s, headers JSON.
- `guardarToken`, `obtenerToken`, `eliminarToken` via `expo-secure-store` (clave `reporteros_token`).
- Interceptor de request: inyecta `Authorization: Bearer <token>` en cada llamada.
- Interceptor de response: ante `401`, elimina el token y dispara logout mediante callback.
- Exporta `TOKEN_KEY`.

### 5.6 Autenticación (`src/context/AuthContext.tsx` + `src/services/authService.ts`)

**Servicios (`authService.ts`):**
- `login(dto)`: `POST /api/v1/auth/login`, guarda token, normaliza usuario.
- `registro(dto)`: `POST /api/v1/auth/registro`, alta como visitante.
- `me()`: `GET /api/v1/auth/me`, perfil del usuario autenticado.
- `logout()`: elimina token.
- `tieneToken()`: verifica presencia de token sin llamar al servidor.

**Contexto (`AuthContext.tsx`):**
- `AuthProvider` expone: `state` (token, usuario, isAuthenticated, isLoading), `login`, `registro`, `logout`, `checkAuth`.
- `checkAuth()` se ejecuta en `useEffect` al montar: si hay token, consulta `/api/v1/auth/me`.
- Pantallas públicas (Login, Registro) vs privadas (pestañas Home, Noticias, Torneos, Perfil) se renderizan según `isAuthenticated`.

### 5.7 Servicios de dominio (`src/services/`)

#### `deportesService.ts`
- `listarCompeticiones()` → `GET /api/v1/competiciones`
- `listarTemporadas()` → `GET /api/v1/temporadas`
- `listarPartidos(temporadaId)` → `GET /api/v1/partidos/por-temporada/{id}`
- `listarTabla(temporadaId)` → `GET /api/v1/temporadas/{id}/clasificacion`
- `obtenerPartido(id)` → `GET /api/v1/partidos/{id}`

#### `articuloService.ts`
- `listarPublicados()` → `GET /api/v1/articulos`
- `obtenerPorSlug(slug)` → `GET /api/v1/articulos/{slug}`

### 5.8 Navegación (`src/navigation/AppNavigator.tsx`)

- `@react-navigation/native-stack` + `@react-navigation/bottom-tabs`.
- **Stack público:** Login, Registro (header oculto).
- **Pestañas privadas:** Home, Noticias, Torneos, Perfil (barra inferior con Ionicons).
- **Pantallas de detalle apiladas:** ArticuloDetalle, PartidoDetalle, TorneoDetalle.
- `AuthProvider` controla qué stack mostrar según estado de autenticación.
- Íconos activos/inactivos: `home`, `newspaper`, `trophy`, `person`.

### 5.9 Pantallas móviles (detallado)

#### `HomeScreen.tsx`
- Pantalla de inicio pública.
- Últimos resultados, próximos encuentros, accesos por disciplina.

#### `LoginScreen.tsx`
- Formulario: email, contraseña.
- Validación local: campos obligatorios.
- Manejo de errores: `error.response?.data?.error` / `message`.
- Enlace a Registro.
- Logo `reporteros-app-web.png`.

#### `RegistroScreen.tsx`
- Formulario: nombre completo, email, contraseña, confirmar contraseña.
- Validaciones: campos obligatorios, contraseñas coinciden, longitud mínima 12 caracteres.
- Alerta de éxito y retorno a login.

#### `NoticiasScreen.tsx`
- Listado de artículos publicados (`FlatList`).
- Orden descendente por fecha de publicación.
- `RefreshControl` para pull-to-refresh.
- Estados: carga, error (con botón reintentar), vacío.
- Navega a `ArticuloDetalle` por `slug`.

#### `ArticuloDetalleScreen.tsx`
- Detalle de noticia por slug.
- Cuerpo, autor, fecha, fuente.

#### `TorneosScreen.tsx`
- Listado de competiciones (`GET /api/v1/competiciones`).
- Agrupadas por deporte (fútbol, básquetbol, esports, otros).
- Orden personalizado para básquetbol.
- Navega a `TorneoDetalle` por `competicionId`.

#### `TorneoDetalleScreen.tsx`
- Ficha de competición y temporadas asociadas.

#### `PartidoDetalleScreen.tsx`
- Detalle de encuentro por `partidoId`.
- Logo de competición, equipos con escudos, marcador (local - visitante), estado.
- Fecha y hora con locale `es-UY` (Uruguay).
- Información: estado, competición, disciplina, fuente, publicado en.

#### `PerfilScreen.tsx`
- Perfil del usuario autenticado (`/api/v1/auth/me`).

### 5.10 Tipos y DTOs (`src/types/index.ts`)

- `LoginRequestDTO`, `LoginResponseDTO`
- `UsuarioInfoDTO` (id, nombre, email, rol, activo)
- `CompeticionReadDTO`, `PartidoReadDTO`, `TemporadaReadDTO`, `StandingsReadDTO`
- `ArticuloReadDTO`
- `AuthState`
- `RootStackParamList` (para tipado de navegación)

### 5.11 Componentes y constantes

- `ArticuloCard.tsx`: tarjeta de noticia con `onPress` para navegación.
- `sportsAssets.ts`: funciones `logoCampeonato(nombre)` y `logoEquipo(nombre)` que devuelven assets de imagen o `null` (fallback a icono de Ionicons).

### 5.12 Estilos y diseño móvil

- Colores: fondo `#f8fafc`, superficies `#fff`, primario `#2563eb`, texto `#0f172a`, secundario `#64748b`.
- Header reducido, menú accesible, filtros plegables (en diseño), marcadores compactos, listas verticales.
- No depende de `hover`; objetivos táctiles cómodos.
- Fecha y hora en horario de Uruguay (`es-UY`).
- SafeAreaView en todas las pantallas.

### 5.13 Comandos y ejecución móvil

Desde `mobile/`:

```bash
# Instalar dependencias
npm install

# Configurar variable de entorno (IP LAN de la PC con la API)
export EXPO_PUBLIC_API_URL="http://<IP-PC>:5279"

# Iniciar dev server (Expo Go)
npx expo start

# Ejecutar en Android / iOS (si se requieren módulos nativos)
npx expo run:android
npx expo run:ios

# Web
npx expo start --web

# Calidad
npx expo lint
npx tsc --noEmit
npx expo-doctor
```

Reglas móviles:
- Si `ios/` y `android/` no existen, se generan con CNG.
- Después de agregar librería con código nativo, se necesita development build (`expo run:android|ios` o `eas build --profile development`).
- Expo Go solo incluye módulos nativos bundled.

---

## 6. Base de datos MySQL (capa de persistencia)

### 6.1 Propósito

MySQL es la **única base de datos operativa** para API, web y futuro móvil. Las aplicaciones cliente no gestionan su propia copia autoritativa. La persistencia se encapsula en Infrastructure.

### 6.2 Entidades principales

| Tabla | Campos clave | Notas |
|---|---|---|
| `deportes` | id, slug, nombre, tipo | tipo: tradicional/esports |
| `juegos` | id, slug, nombre | Solo esports |
| `competiciones` | id, deporte_id, juego_id?, nombre, ambito, formato | |
| `temporadas` | id, competicion_id, etiqueta, inicio, fin, estado, reglas_json | Vigencia y reglamento por temporada |
| `equipos` | id, nombre, slug, region?, url_logo? | Datos mínimos |
| `equipos_temporada` | id, temporada_id, equipo_id | Índice único `(temporada_id, equipo_id)` |
| `partidos` | id, temporada_id, equipo_local_id, equipo_visitante_id, programado_en, estado, puntos_local?, puntos_visitante?, version, publicado_en?, actualizado_en | Reglas específicas y FK |
| `eventos_partido` | id, partido_id, tipo_evento, minuto_o_ronda?, metadatos_json? | |
| `revisiones_resultado` | id, partido_id, editor_usuario_id, anterior_json, nuevo_json, motivo, cambiado_en | Historial inmutable |
| `fuentes` | id, titulo, url?, capturado_en?, confianza?, atribución | |
| `articulos` | id, autor_usuario_id, slug, titulo, resumen, cuerpo, estado, publicado_en?, actualizado_en | No publicar borradores |
| `articulos_deporte` | articulo_id, deporte_id | PK compuesta |
| `usuarios` | id, nombre, email, password_hash, rol, activo, version_sesión | Password hasheado |
| `registros_auditoria` | id, actor_usuario_id, accion, tipo_entidad, entidad_id, ocurrido_en, detalles_json | |

### 6.3 Reglas relacionales críticas

- Equipo local ≠ visitante. Ambos habilitados en la temporada.
- Puntuación solo valores no negativos; no nulos cuando se publica resultado final.
- Partido `finalizado` no cambia sin corrección justificada, autorización, control de versión y auditoría.
- `unique(slug)` donde corresponda.
- Índices: `(season_id, scheduled_at)`, `(status, published_at)`, `(competition_id, start_at)`.
- FK con `ON DELETE RESTRICT` cuando hay historial.
- `version` entero monotónico para concurrencia optimista.

### 6.4 Migraciones versionadas

`Inicial`, `SeedDatosPrueba`, `AddPasswordHash`, `SeedDatosPruebaAmpliado`, `AddSimulacionYEquipos2026`.

Aplicar con: `cd src/Reporteros.Api && dotnet ef database update`.

Total sembrado: 254 filas en 14 entidades (3 deportes, 30 equipos, 13 temporadas, 54 partidos, 15 noticias, auditoría, etc.).

---

## 7. Requisitos funcionales y no funcionales

### 7.1 Requisitos funcionales (RF)

| ID | Prioridad | Requisito |
|---|---|---|
| RF-01 | P0 | Visitante consulta inicio sin autenticar |
| RF-02 | P0 | Filtra encuentros por fútbol, básquetbol y esports |
| RF-03 | P0 | Filtra por competición y rango de fechas |
| RF-04 | P0 | Consulta ficha con estado, participantes, resultado, fuente y última actualización |
| RF-05 | P0 | Consulta competición con temporada y formato |
| RF-06 | P0 | Consulta listado y ficha de equipos |
| RF-07 | P0 | Visualiza clasificación si el reglamento soporta tabla |
| RF-08 | P0 | Consulta cuadro/serie esports por videojuego y formato |
| RF-09 | P0 | Consulta noticias publicadas y su fecha de actualización |
| RF-10 | P0 | Editor inicia sesión y termina sesión |
| RF-11 | P0 | Admin asigna/revoca roles autorizados |
| RF-12 | P0 | Editor gestiona competiciones, temporadas, equipos y encuentros |
| RF-13 | P0 | Editor guarda contenido en borrador sin publicarlo |
| RF-14 | P0 | Revisor autorizado publica/corrige resultado con validaciones |
| RF-15 | P0 | Sistema registra usuario, instante y motivo de corrección |
| RF-16 | P0 | Datos públicos excluyen borradores y resultados no aprobados |
| RF-17 | P0 | Sistema bloquea relaciones inconsistentes y marcadores inválidos |
| RF-18 | P0 | Noticia puede estar en borrador, revisión y publicada |
| RF-19 | P1 | Busca por equipo, competición y noticia |
| RF-20 | P1 | Ficha ampliada de jugador con estadísticas |
| RF-21 | P1 | Filtros por temporada, región, género o categoría |
| RF-22 | P1 | Editor previsualiza noticia y registra procedencia de imagen |
| RF-23 | P2 | Importa datos mediante integración autorizada |
| RF-24 | P2 | Usuario guarda favoritos y recibe notificaciones |

### 7.2 Requisitos no funcionales (RNF)

| ID | Criterio |
|---|---|
| RNF-01 | Operaciones protegidas autorizadas también en servidor |
| RNF-02 | Formularios validan cliente y servidor |
| RNF-03 | Interfaz operable desde 360px y desktop |
| RNF-04 | Navegación por teclado y etiquetas accesibles |
| RNF-05 | Contraste objetivo WCAG AA |
| RNF-06 | No se publica información marcada provisional |
| RNF-07 | Fechas almacenadas como instante y presentadas en America/Montevideo |
| RNF-08 | Respaldos y documentación de recuperación |
| RNF-09 | Contraseñas almacenadas con hash moderno |
| RNF-10 | Errores internos no revelan secretos |
| RNF-11 | Usable en equipos y conexiones modestos |

### 7.3 Reglas de negocio (RN)

- **RN-01:** Solo datos aprobados son públicos como resultados confirmados.
- **RN-02:** Corregir marcador publicado requiere rol autorizado, motivo y auditoría.
- **RN-03:** Una misma fuente puede asociarse a varios registros.
- **RN-04:** Ausencia de dato no se transforma en valor cero.

Estados de encuentro: `scheduled` → `in_progress` → `pending_review` → `final`; alternativas `postponed`, `suspended`, `cancelled`.

Fútbol: marcadores enteros ≥ 0; victoria 3 pts, empate 1, derrota 0 (propuesta, no automática).  
Básquetbol: puntos enteros no negativos; tiempos suplementarios solo con detalle.  
Esports: torneo asociado a videojuego; series BO1/BO3/BO5.

Flujo editorial: `draft` → `in_review` → `published` → `archived`; opcional `rejected` con comentario.

---

## 8. Diseño e identidad visual

### 8.1 Marca

- Nombre: **REPORTEROS** (lectura dual: *reporteros* + *teros*, ave nacional).
- Descriptor: Centro de información deportiva uruguaya.
- Eslogan principal (propuesta): «El deporte uruguayo tiene quien lo cuente.»

### 8.2 Paleta

| Uso | Color |
|---|---|
| Fondo general | `#0B1018` |
| Paneles | `#172334` |
| Identidad, CTA | `#58B8F8` |
| Texto principal | `#F5F8FC` |
| Estado en vivo real | `#25CC93` |
| Errores | `#F26873` |
| Básquetbol | `#F0A25A` |
| Esports | `#A395FF` |

### 8.3 Tipografía

- Sora 600–800: títulos y marca.
- Inter 400–700: texto y controles, cifras tabulares.
- Fallback: system-ui.

### 8.4 Componentes de diseño

`SiteHeader`, `SportSwitcher`, `MatchCard`, `Scoreboard`, `CompetitionBadge`, `StandingsTable`, `NewsCard`, `FilterBar`, `SourceLabel`, `TeamAvatar`, `StatusPill`, `EmptyState`, `ErrorState`, `Skeleton`, `ModalConfirm`, `AdminGrid`, `AuditDiff`.

### 8.5 Móvil (diseño específico)

- Header reducido, menú accesible, filtros plegables.
- Marcadores compactos y listas verticales.
- No depender de hover; tablas con desplazamiento horizontal señalado.
- Objetivos táctiles cómodos.
- Fecha/hora en `es-UY` (Uruguay).
- Accesibilidad objetivo WCAG AA; foco visible; texto alternativo; no comunicar estados solo por color.

---

## 9. Roadmap e hitos (gestión)

| Hito | Contenido | Gate |
|---|---|---|
| H0 | Descubrimiento y aprobación | Docente acepta recorte |
| H1 | Diseño y fundación | App arranca en dos PCs con seed |
| H2 | Vertical deportiva completa | TC críticos de publicación pasan |
| H3 | Cobertura de tres disciplinas | Demos coherentes de los tres deportes |
| H4 | Editorial e integración | Flujo de noticia completo |
| H5 | Calidad y entrega | Sin S1/S2, demo reproducible |

P0: esquema mínimo, login/permisos, competición/temporada/equipos, calendario, ficha encuentro, resultado y auditoría, clasificación, esports serie, noticia, home.  
P1: búsqueda, media, estadísticas detalladas, calidad de datos.  
P2: proveedores externos, vivo, perfiles y comunidad.

Estrategia obligatoria: **API-first** (DB + API antes que Web; móvil al final reutilizando endpoints).

---

## 10. Instalación y ejecución local

### 10.1 Backend (API ASP.NET Core)

Requisitos: .NET SDK 10 (`global.json`), Git, MySQL 8 o MariaDB local.

```bash
git clone https://github.com/JMGProgrammer/Obligatorio-DYDA-2026.git
cd Obligatorio-DYDA-2026

# Configurar cadena de conexión (no commitear credenciales)
cd src/Reporteros.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=reporteros;User=<USER>;Password=<PASS>;"

dotnet tool restore
dotnet restore Reporteros.sln
dotnet ef database update
dotnet run --project src/Reporteros.Api
```

API: `http://localhost:5279` / `https://localhost:7045`.  
Comprobar: `curl http://localhost:5279/health`. OpenAPI: `/openapi/v1.json`.

### 10.2 Web (Blazor)

```bash
dotnet run --project src/Reporteros.Web
```

Web: `http://localhost:5188` / `https://localhost:7189`.

### 10.3 Cliente móvil (Expo + React Native)

Desde `mobile/`:

```bash
npm install
export EXPO_PUBLIC_API_URL="http://<IP-PC>:5279"
npx expo start
```

Para emulador Android por defecto usa `10.0.2.2:5279`. En celular físico usar IP LAN de la PC.

```bash
npx expo run:android
npx expo run:ios
npx expo lint
npx tsc --noEmit
npx expo-doctor
```

---

## 11. Verificación y calidad

Backend: `dotnet build`, `dotnet test`, `dotnet format Reporteros.sln --verify-no-changes`, `dotnet build Reporteros.sln --configuration Release`.

Pruebas de contrato por endpoint: happy path, validación, `401`, `403`, `404`, `409` y serialización. Consultas vía HTTP.

Prueba de independencia: con API desplegada, consultar mismo partido desde navegador y curl/Postman; deben coincidir ID, estado y marcador.

Móvil: `npx expo lint`, `npx tsc --noEmit`, `npx expo-doctor`.

---

## 12. Riesgos conocidos

- CORS afecta principalmente a clientes web de navegador; no sustituye auth.
- El móvil necesita URL accesible desde el dispositivo (no `localhost` del PC), certificados válidos y almacenamiento seguro de credenciales (`expo-secure-store`).
- Expo Go solo incluye módulos nativos bundled; tras agregar librería nativa se necesita development build.
- Credencial histórica de Aiven expuesta en historial: rotar en proveedor. `appsettings.Development.json` con credenciales reales retirado del repositorio.
- No commitear `bin/`, `obj/`, `appsettings.Development.json` ni connection strings.

---

## 13. Criterio de éxito transversal

Una corrección autorizada de resultado realizada por la API actualiza la información que obtiene Blazor y que obtendrá un cliente móvil, sin duplicar consultas SQL, validaciones ni fórmulas de posiciones en cada frontend.

---

## 14. Nota de entrega

- Entrega el domingo; defensa conjunta con los profesores de DDM y DYDA.
- Solo uno de los integrantes realiza la entrega del obligatorio.
- Correos electrónicos ya cargados en la tabla de integrantes al inicio del documento.

---

*Documento generado a partir del monorepo `Obligatorio-DYDA-2026` (README.md, AGENTS.md, CHANGELOG.md, VERSION, docs/) y del código fuente del cliente móvil en `mobile/`. Última actualización: 2026-12-11.*

---
