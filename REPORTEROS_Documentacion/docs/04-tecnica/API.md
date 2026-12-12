# API | Contrato REST ASP.NET Core

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> **Stack confirmado por el equipo:** ASP.NET Core Web API (C#) · MySQL · Blazor Web App (.NET) · Expo + React Native (Expo Go) vía HTTP/JSON.
> Estado: especificación de trabajo; validar exigencias específicas con la docencia.

## Base técnica
ASP.NET Core Web API (`ControllerBase`, `[ApiController]`), JSON por HTTPS, prefijo `/api/v1`. La API es la única puerta de acceso a dominio y MySQL para Blazor y móvil. Versionar cambios incompatibles y publicar OpenAPI.

## Endpoints implementados
Fuente de verdad: `/openapi/v1.json` en entorno de desarrollo. En esta tabla no aparecen rutas planificadas que aún no existen (`/auth/logout`, `/admin/audit`).

| Método | Ruta | Acceso | Función |
|---|---|---|---|
| GET | `/health` | Público | Comprobación de vida |
| GET | `/api/v1/deportes` | Público | Disciplinas |
| GET | `/api/v1/competiciones` · `/{id}` | Público | Catálogo y ficha de competición |
| GET | `/api/v1/temporadas` | Público | Catálogo completo de temporadas (con competición) |
| GET | `/api/v1/temporadas/por-competicion/{id}` | Público | Temporadas de una competición |
| GET | `/api/v1/temporadas/{id}` · `/{id}/equipos` | Público | Ficha de temporada y equipos inscritos |
| GET | `/api/v1/temporadas/{id}/clasificacion` | Público | Tabla de posiciones |
| GET | `/api/v1/equipos` · `/{id}/perfil` | Público | Catálogo de equipos y perfil con temporadas, partidos y palmarés |
| GET | `/api/v1/partidos?fecha=YYYY-MM-DD&deporteId=...` | Público | Agenda y resultados filtrados |
| GET | `/api/v1/partidos/{id}` · `/por-temporada/{id}` | Público | Ficha y fixture por temporada |
| GET | `/api/v1/articulos` · `/{slug}` | Público | Noticias publicadas |
| POST | `/api/v1/auth/login` | Público | Ingreso; devuelve JWT |
| POST | `/api/v1/auth/registro` | Público | Alta de cuenta como visitante |
| GET | `/api/v1/auth/me` | Bearer | Usuario del token |
| POST · PUT · DELETE | `/api/v1/competiciones`, `/api/v1/temporadas`, `/api/v1/equipos` | `admin` | Alta en colección, actualización y eliminación por ID. Se conservan registros vinculados |
| PUT · DELETE | `/api/v1/temporadas/{id}/equipos/{equipoId}` | `admin` | Inscribir o retirar un equipo |
| GET · POST · PUT · DELETE | `/api/v1/admin/usuarios` | `admin` | Consultar y crear usuarios, modificar roles, activar o desactivar por ID |
| GET · POST · PUT · DELETE | `/api/v1/admin/juegos` · `/api/v1/admin/fuentes` | GET: `admin,editor,revisor` · escrituras: `admin` | Consultar y mantener referencias |
| POST | `/api/v1/partidos` | `admin,editor` | Programar encuentro |
| PUT · DELETE | `/api/v1/partidos/{id}` | `admin` | Reprogramar o cancelar pendiente con su versión vigente |
| GET | `/api/v1/admin/partidos/por-temporada/{id}` | `admin,editor,revisor` | Consultar marcadores y versiones para la mesa |
| PUT | `/api/v1/partidos/{id}/resultado` | `admin,editor,revisor` | Editor envía provisional. Admin o revisor confirma y rectifica con motivo |
| GET | `/api/v1/admin/articulos` | `admin,editor,revisor` | Mesa editorial por rol y autor |
| POST | `/api/v1/admin/articulos` | `admin,editor` | Crear borrador |
| PUT | `/api/v1/admin/articulos/{id}` | `admin,editor` | Editar borrador o rechazada con su versión vigente |
| POST | `/api/v1/admin/articulos/{id}/revision?version={version}` | `admin,editor` | Enviar a revisión |
| PUT | `/api/v1/admin/articulos/{id}/revision` | `admin,revisor` | Aprobar o rechazar una nota ajena con motivo |
| POST | `/api/v1/admin/articulos/{id}/publish?version={version}` | `admin,revisor` | Publicar nota aprobada |
| DELETE | `/api/v1/admin/articulos/{id}?version={version}` | `admin,revisor` · editor sobre borrador propio o rechazado propio | Archivar nota |
| GET · PUT · POST | `/api/v1/simulacion/estado`, `/config`, `/avanzar`, `/generar-fixture/{temporadaId}` | Estado público. Configuración y avance: `admin`. Fixture: `admin,editor` | Simulación de demostración, limitada a encuentros con la fuente de simulación. Las crónicas automáticas se rotulan como simuladas |

El autor de un artículo y el editor de un resultado **se derivan del claim `NameIdentifier` del JWT**; la API ignora cualquier ID enviado por el cliente. Los filtros de temporada de la Web consumen `GET /api/v1/temporadas`, por lo que no dependen de IDs fijos.

## Contratos generales
- Respuestas `200`/`201`/`204`, `400` por datos inválidos, `401` sin autenticación válida, `403` por permisos, `404` por ausencia, `409` por conflicto o dependencias, `429` por exceso de intentos y `500` genérico.
- `application/json` en respuestas normales. Las validaciones del framework y el manejador global devuelven `ProblemDetails`. Algunos endpoints preexistentes conservan el campo `error`.
- Los listados actuales devuelven colecciones completas.
- Fechas ISO-8601 con zona/UTC; no enviar texto ambiguo como `30/10 21:00`.
- El DTO de partidos informa `estado`, `fuenteTitulo`, `publicadoEn`, `actualizadoEn` y `version`.
- Nombres de campos camelCase; contratos DTO estables y sin entidades EF ni hashes.

## Autorización
Separar `api/v1/admin/*` de lectura pública; aplicar `[Authorize(Policy=...)]` y validación a nivel de recursos cuando corresponda. **CORS no es autenticación.** En Interactive Server, las solicitudes API pueden ejecutarse desde servidor web; para móvil se requiere esquema compatible con cliente remoto, aún por especificar.

## Ejemplo de request
```http
PUT /api/v1/partidos/42/resultado
Content-Type: application/json
Authorization: Bearer <token>

{"puntosLocal":2,"puntosVisitante":1,"estado":"finalizado","version":3,"motivo":"Acta revisada"}
```
El token se obtiene de `POST /api/v1/auth/login` y se envía como `Bearer` en todas las operaciones protegidas.

## Testing obligatorio
Para cada endpoint: happy path, validación, 401, 403, 404, 409 y serialización; ejecutar consultas a través de HTTP, no directamente al servicio desde Blazor.
