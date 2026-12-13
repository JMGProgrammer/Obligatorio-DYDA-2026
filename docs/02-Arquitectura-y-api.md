# 2. Arquitectura y API

## 2.1 Arquitectura obligatoria

```
Blazor Web App ──HTTP/JSON──▶ ASP.NET Core Web API ──▶ Servicios ──▶ Repositorios (EF Core) ──▶ MySQL
Expo / móvil         ───────HTTP/JSON─────────────▶ (mismo contrato)
```

**Regla esencial:** Blazor y el móvil no consultan MySQL directamente. Toda escritura, autorización, validación y regla de negocio reside detrás de la API.

## 2.2 Capas de la API

| Área | Puede | No puede |
| :---- | :---- | :---- |
| `Api/Controllers` | HTTP, auth, mapeo DTO, status codes, OpenAPI | Concentrar reglas o SQL ad hoc |
| `Api/Services` | Casos de uso, validaciones y políticas de publicación | Componentes UI |
| `Api/Models` | Entidades, value objects e invariantes | Depender de Blazor |
| `Api/DTOs` | DTO públicos y esquemas de contrato | Exponer entidades persistentes / DbContext |
| `Api/Repositories` | Acceso a datos y consultas | Definir reglas de presentación |

## 2.3 Endpoints implementados

Fuente de verdad: `/openapi/v1.json` en entorno de desarrollo.

| Método | Ruta | Acceso | Función |
| :---- | :---- | :---- | :---- |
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

## 2.4 Contratos generales

- Respuestas `200/201/204`, `400`, `401`, `403`, `404`, `409`, `429`, `500`.
- `application/json` en respuestas normales; `ProblemDetails` para errores.
- Fechas ISO-8601 UTC; no texto ambiguo.
- camelCase; DTO estables sin entidades EF ni hashes.
- `version` entero monotónico para concurrencia optimista.
- Estados de partido: `programado`, `en_juego`, `provisional`, `finalizado`, `publicado`, `aprobado`, `corregido`, `suspendido`, `cancelado`.
- Estados de noticia: `borrador` → `en_revision` → `aprobado` → `publicado`, con `rechazado` (motivo obligatorio) y `archivado`.

### Ejemplo de request

```http
PUT /api/v1/partidos/42/resultado
Content-Type: application/json
Authorization: Bearer <token>

{"puntosLocal":2,"puntosVisitante":1,"estado":"finalizado","version":3,"motivo":"Acta revisada"}
```

## 2.5 Autenticación y autorización

- JWT Bearer emitido en `POST /api/v1/auth/login`; valida firma, issuer, audience y expiración.
- Roles en minúsculas: `visitante`, `editor`, `revisor`, `admin`.
- El autor de un artículo y el editor de un resultado se derivan del claim `NameIdentifier` del JWT; la API ignora cualquier ID enviado por el cliente.
- Rate limiting: máximo 9 solicitudes de auth por IP por minuto (`429` con `Retry-After`).
- `401` cuando falta autenticación; `403` cuando existe identidad pero falta permiso.

## 2.6 CORS

- Política `ReporterosClientes` en `Program.cs` con orígenes explícitos (`Cors:OrígenesPermitidos`).
- Valores por defecto para Blazor en desarrollo; failsafe de lista vacía en producción.
