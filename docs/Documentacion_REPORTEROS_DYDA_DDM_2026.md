# **REPORTEROS — Documentación consolidada**

> **Producto:** Centro de información deportiva uruguaya (fútbol, básquetbol y esports).  
> **Materias integradas:** Diseño y Desarrollo de Aplicaciones (DYDA) + Desarrollo de Dispositivos Móviles (DDM) — 2026.  
> **Repositorio:** https://github.com/JMGProgrammer/Obligatorio-DYDA-2026.git (rama `main`).  
> **Cliente móvil:** carpeta `mobile/` (Expo + React Native).  
> **Equipo:** Juan Meny · Mateo Rilla · Facundo Villalba.  
> **Última actualización:** 2026-12-13.

---

# **Índice general** {#índice-general}

[**1. Descripción y alcance del sistema**](#1.-descripción-y-alcance-del-sistema)  
[**2. Arquitectura y API**](#2.-arquitectura-y-api)  
[**3. Base de datos y persistencia**](#3.-base-de-datos-y-persistencia)  
[**4. Web Blazor**](#4.-web-blazor)  
[**5. Cliente móvil (Expo + React Native)**](#5.-cliente-móvil-expo--react-native)  
[**6. Pruebas y calidad**](#6.-pruebas-y-calidad)  
[**7. Guía para la defensa**](#7.-guía-para-la-defensa)

---

# **1. Descripción y alcance del sistema** {#1.-descripción-y-alcance-del-sistema}

## **1.1 Datos de la entrega** {#1.1-datos-de-la-entrega}

| Campo | Información |
| :---- | :---- |
| Proyecto | REPORTEROS — Centro de información deportiva uruguaya |
| Materias | DYDA + DDM 2026 |
| Backend | C# (.NET 10), ASP.NET Core Web API |
| Frontend web | Blazor Web App (Interactive Server) |
| Frontend móvil | TypeScript, Expo SDK 58, React Native 0.88.2 |
| Base de datos | MySQL vía EF Core + Pomelo + MySqlConnector |
| Autenticación | JWT Bearer (admin, editor, revisor, visitante) |
| Comunicación | HTTP/JSON (mismo contrato Blazor + móvil) |
| Integrantes | Juan Meny, Mateo Rilla, Facundo Villalba |
| Fecha de entrega | Por completar |

## **1.2 Introducción** {#1.2-introducción}

REPORTEROS es un centro de información deportiva uruguaya que cubre fútbol, básquetbol y esports. Está compuesto por tres capas que comparten un único contrato estable:

1. **API ASP.NET Core Web API** (.NET 10) — frontera de confianza, autenticación JWT, reglas de negocio, persistencia MySQL vía EF Core.
2. **Web Blazor Web App** (Interactive Server) — consume exclusivamente la API por HTTP/JSON.
3. **Cliente móvil Expo + React Native** — consume exclusivamente la API por HTTP/JSON.

## **1.3 Alcance funcional** {#1.3-alcance-funcional}

- Catálogos: deportes, competiciones, temporadas, equipos.
- Partidos: agenda, resultados, correcciones con auditoría.
- Clasificaciones: tabla de posiciones por temporada.
- Editorial: noticias con flujo borrador → revisión → aprobado → publicado.
- Usuarios: registro, login JWT, roles, administración de cuentas.

## **1.4 Funcionalidades excluidas** {#1.4-funcionalidades-excluidas}

Notificaciones push, cámara, búsqueda avanzada desde móvil, favoritos, despliegue en tiendas.

## **1.5 Decisiones técnicas** {#1.5-decisiones-técnicas}

- **API-first:** Blazor y el móvil nunca consultan MySQL directamente. Toda regla de negocio reside detrás de la API.
- **Autenticación:** el autor/editor se deriva del claim `NameIdentifier` del JWT; la API ignora IDs enviados por el cliente.
- **Sesión Blazor:** `sessionStorage` protegido por pestaña.
- **Credenciales:** `appsettings.Development.json` retirado del repositorio; `Jwt:Key` obligatoria fuera de Development.

---

# **2. Arquitectura y API** {#2.-arquitectura-y-api}

## **2.1 Arquitectura obligatoria** {#2.1-arquitectura-obligatoria}

```
Blazor Web App ──HTTP/JSON──▶ ASP.NET Core Web API ──▶ Servicios ──▶ Repositorios (EF Core) ──▶ MySQL
Expo / móvil         ───────HTTP/JSON─────────────▶ (mismo contrato)
```

**Regla esencial:** Blazor y el móvil no consultan MySQL directamente.

## **2.2 Capas de la API** {#2.2-capas-de-la-api}

| Área | Puede | No puede |
| :---- | :---- | :---- |
| Controllers | HTTP, auth, mapeo DTO, status codes | Reglas o SQL ad hoc |
| Servicios | Casos de uso, validaciones, publicación | Componentes UI |
| Models | Entidades, invariantes | Depender de Blazor |
| DTOs | DTO públicos, contratos | Exponer entidades EF / DbContext |
| Repositories | Acceso a datos | Reglas de presentación |

## **2.3 Endpoints principales** {#2.3-endpoints-principales}

| Método | Ruta | Acceso | Función |
| :---- | :---- | :---- | :---- |
| GET | `/health` | Público | Comprobación de vida |
| GET | `/api/v1/deportes` | Público | Disciplinas |
| GET | `/api/v1/competiciones` · `/{id}` | Público | Catálogo y ficha |
| GET | `/api/v1/temporadas` | Público | Catálogo de temporadas |
| GET | `/api/v1/temporadas/{id}/clasificacion` | Público | Tabla de posiciones |
| GET | `/api/v1/equipos` · `/{id}/perfil` | Público | Equipos y perfil |
| GET | `/api/v1/partidos` · `/{id}` | Público | Agenda y ficha |
| GET | `/api/v1/articulos` · `/{slug}` | Público | Noticias |
| POST | `/api/v1/auth/login` | Público | Login JWT |
| POST | `/api/v1/auth/registro` | Público | Alta visitante |
| GET | `/api/v1/auth/me` | Bearer | Perfil del token |
| PUT | `/api/v1/partidos/{id}/resultado` | admin,editor,revisor | Publicar/corregir resultado |
| POST·PUT·DELETE | `/api/v1/competiciones`, `/api/v1/temporadas`, `/api/v1/equipos` | admin | CRUD catálogos |
| POST | `/api/v1/admin/articulos` | admin,editor | Crear borrador |
| POST | `/api/v1/admin/articulos/{id}/publish?version=...` | admin,revisor | Publicar nota |

## **2.4 Contratos generales** {#2.4-contratos-generales}

- Respuestas `200/201/204`, `400`, `401`, `403`, `404`, `409`, `429`, `500`.
- `application/json`; `ProblemDetails` para errores.
- Fechas ISO-8601 UTC; camelCase.
- `version` entero monotónico (concurrencia optimista).
- Estados de partido: `programado`, `en_juego`, `provisional`, `finalizado`, `publicado`, `aprobado`, `corregido`, `suspendido`, `cancelado`.
- Estados de noticia: `borrador` → `en_revision` → `aprobado` → `publicado`.

## **2.5 Autenticación y autorización** {#2.5-autenticación-y-autorización}

- JWT Bearer en `POST /api/v1/auth/login`; valida firma, issuer, audience, expiración.
- Roles: `visitante`, `editor`, `revisor`, `admin`.
- `401` sin autenticación; `403` sin permiso.
- Rate limiting: 9 solicitudes de auth por IP por minuto (`429` con `Retry-After`).

---

# **3. Base de datos y persistencia** {#3.-base-de-datos-y-persistencia}

## **3.1 Entidades principales** {#3.1-entidades-principales}

14 entidades: `deportes`, `juegos`, `competiciones`, `temporadas`, `equipos`, `equipos_temporada`, `partidos`, `eventos_partido`, `revisiones_resultado`, `fuentes`, `articulos`, `articulos_deporte`, `usuarios`, `registros_auditoria`, más `EstadosSimulacion`.

## **3.2 Migraciones** {#3.2-migraciones}

`Inicial`, `SeedDatosPrueba`, `AddPasswordHash`, `SeedDatosPruebaAmpliado`, `AddSimulacionYEquipos2026`.

Aplicar: `cd src/Reporteros.Api && dotnet ef database update`.

Total sembrado: 254 filas en 14 entidades.

## **3.3 Reglas relacionales críticas** {#3.3-reglas-relacionales}

- Equipo local ≠ visitante; ambos habilitados en la temporada.
- Puntuación no negativa; partido finalizado no cambia sin corrección justificada + autorización + versión + auditoría.
- `unique(slug)`; índices en `(season_id, scheduled_at)`, `(status, published_at)`, `(competition_id, start_at)`.
- FK con `ON DELETE RESTRICT` cuando hay historial.

## **3.4 Reglas de negocio** {#3.4-reglas-de-negocio}

- **RN-01:** Solo datos aprobados son públicos.
- **RN-02:** Corregir marcador publicado requiere rol autorizado, motivo y auditoría.
- **RN-03:** Una misma fuente puede asociarse a varios registros.
- **RN-04:** Ausencia de dato no se transforma en cero.

---

# **4. Web Blazor** {#4.-web-blazor}

## **4.1 Responsabilidades** {#4.1-responsabilidades}

Blazor consume exclusivamente la API por HTTP/JSON. No inyecta `ReporterosDbContext` en componentes Razor.

## **4.2 Páginas implementadas** {#4.2-páginas-implementadas}

`/`, `/partidos`, `/partidos/{id}`, `/clasificacion`, `/competiciones`, `/competiciones/{id}`, `/equipos`, `/equipos/{id}`, `/noticias`, `/noticia/{slug}`, `/admin/*`.

## **4.3 Autorización** {#4.3-autorización}

- Verifica `/api/v1/auth/me` antes de renderizar formularios admin.
- Ocultar menú admin es solo UX; la validación real ocurre en la API.
- Sesión en `sessionStorage` protegido; `AuthorizationMessageHandler` adjunta Bearer por solicitud.

## **4.4 Componentes reutilizables** {#4.4-componentes-reutilizables}

`ScoreStrip`, `LeadStory`, `HeadlineList`, `MatchGroup`, `StandingsWidget`, `SkeletonRows`, `SkeletonDetail`, `AssetResolver`.

---

# **5. Cliente móvil (Expo + React Native)** {#5.-cliente-móvil-expo--react-native}

## **5.1 Vista general** {#5.1-vista-general}

- `mobile/` fuera de `Reporteros.sln`; comparte solo el contrato HTTP/JSON.
- Expo SDK 58, React Native 0.88.2, TypeScript estricto.
- Alcance: solo lectura (consulta pública y autenticación).

## **5.2 Pantallas** {#5.2-pantallas}

Login, Registro, Home, Noticias, Detalle de noticia, Torneos, Detalle de torneo, Detalle de partido, Perfil.

## **5.3 Capa de red** {#5.3-capa-de-red}

- `axios` con base URL configurable (`EXPO_PUBLIC_API_URL`).
- `expo-secure-store` para JWT.
- Interceptor request inyecta Bearer; interceptor response maneja `401` (logout).

## **5.4 Navegación** {#5.4-navegación}

`@react-navigation/native-stack` + `@react-navigation/bottom-tabs`. Stack público (Login, Registro) + pestañas privadas (Home, Noticias, Torneos, Perfil).

## **5.5 Defectos conocidos (corregir antes de entregar)** {#5.5-defectos-conocidos}

- `package.json` declara `"typescript": "^7.0.2"` (inexistente; usar `^5.x`).
- Falta script de lint en `package.json`.
- `mobile/AGENTS.md` dice Expo Router pero el código usa React Navigation (unificar).
- Falta manejo de `409` en el interceptor axios.
- Falta pruebas móviles (Jest).

---

# **6. Pruebas y calidad** {#6.-pruebas-y-calidad}

## **6.1 Backend** {#6.1-backend}

- `dotnet build Release`: 0 errores, 0 advertencias.
- `dotnet format --verify-no-changes`: sin cambios.
- `dotnet test`: 30/30 pruebas verdes.
- Pruebas de contrato por endpoint: happy path, 401, 403, 404, 409, serialización.

## **6.2 Móvil** {#6.2-móvil}

- `npm test`: 11/11 pruebas verdes.
- `npx tsc --noEmit`: sin errores (tras corregir versión TS).
- `npx expo lint`: disponible tras agregar script.

## **6.3 CI** {#6.3-ci}

GitHub Actions: formato y compilación Release en cada push/PR.

## **6.4 Pendientes** {#6.4-pendientes}

- Pruebas manuales en vivo Blazor (`TC-API-01`, `TC-API-02`).
- Checklist manual CRUD de 14 entidades contra MySQL local.
- Rotar credencial de Aiven (historial Git hasta `09d96ca`).
- Cerrar `CHANGELOG.md` para la entrega (W5).

---

# **7. Guía para la defensa** {#7.-guía-para-la-defensa}

## **7.1 Presentación sugerida** {#7.1-presentación-sugerida}

Parte 1 — Problema y modelo: necesidad de REPORTEROS, por qué API-first, quién consume la API.  
Parte 2 — Arquitectura: capas de la API, Blazor y móvil como consumidores, no tocan MySQL.  
Parte 3 — Demostración: login, consulta pública, panel admin, publicación de resultado con auditoría.  
Parte 4 — Preguntas y respuestas: ver tabla en `docs/07-Guia-para-la-defensa.md`.

## **7.2 Checklist de entrega** {#7.2-checklist-de-entrega}

```
[ ] dotnet build → sin errores
[ ] dotnet test → pruebas en verde
[ ] dotnet format --verify-no-changes → sin cambios
[ ] npm install (mobile) → sin errores
[ ] npx tsc --noEmit (mobile) → sin errores
[ ] Expo Go abre login + home
[ ] Login y registro contra API real
[ ] Detalle de noticia y partido cargan datos
[ ] No hay credenciales commiteadas
[ ] VERSION y CHANGELOG.md actualizados
[ ] Capturas de app y web incluidas
[ ] mobile/AGENTS.md coincide con React Navigation
[ ] package.json con script lint y TS versión real
[ ] Correos reales en ENTREGA_REPORTEROS_DDM_DYDA_2026.md
[ ] Localidad marcada (Rosario / Colonia)
```

---

*Documento generado a partir del monorepo `Obligatorio-DYDA-2026`. Listo para exportar a PDF o DOCX y subir a Drive.*
