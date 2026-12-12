# API-EVIDENCE — Evidencias del GATE API

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> Propósito: documentar la evidencia de que la API está estable antes de considerar cerrado el gate A4.

## Criterio del gate

Según `ROADMAP.md`, la API se considera estable cuando:

1. Las migraciones están aplicadas y el seed es reproducible.
2. Los tests de integración están verdes.
3. La API responde correctamente ante un cliente HTTP independiente (curl/Postman), cubriendo `TC-API-01..07`.
4. La verificación integral de la DB local pasó: CRUD de las 14 entidades, transacciones y concurrencia.

## Estado actual

| Criterio | Estado | Observación |
|---|---|---|
| Migraciones aplicadas | ✅ | `Inicial`, `SeedDatosPrueba`, `AddPasswordHash`, `SeedDatosPruebaAmpliado` aplicadas en la DB local. |
| Seed reproducible | ✅ | 254 filas en 14 entidades; `dotnet ef database update` desde cero recrea el dataset. |
| Tests de integración y dominio | ✅ | Verificación del 7 de diciembre con SQLite en memoria: 9 pruebas de dominio y 12 de integración. |
| Cliente HTTP independiente | ✅ | Consultas públicas y conexión fallida con `curl.exe` en local. Permisos, conflicto, reversión y validación con `curl` contra Kestrel y SQLite descartable. |
| Verificación integral DB | ⏳ | Transacciones y concurrencia verificadas en tests; falta checklist manual de CRUD completo de las 14 entidades contra MySQL local. |

## Matriz TC-API-01..07

| ID | Prueba | Comando / procedimiento | Esperado | Estado |
|---|---|---|---|---|
| TC-API-01 | Blazor lista partidos con API online | `GET /api/v1/partidos/por-temporada/1` con API levantada; verificar respuesta desde Blazor. | 200 con JSON; Blazor renderiza sin consulta MySQL directa. | ⏳ |
| TC-API-02 | API detenida | Detener la API y cargar una página de partidos en Blazor. | Mensaje recuperable; no hay fallback a DB. | ⏳ |
| TC-API-03 | Editor sin permiso llama PUT directo | `PUT /api/v1/partidos/1/resultado` con token de rol `visitante` o sin permiso. | 403. | ✅ |
| TC-API-04 | Móvil simulado llama GET | `curl`/Postman/`HttpClient` con el mismo DTO que consume Blazor. | 200 con mismo DTO; ID, estado y marcador coinciden. | ✅ |
| TC-API-05 | Corrección versión antigua | `PUT /api/v1/partidos/{id}/resultado` con `version` desactualizada. | 409 sin pérdida de datos. | ✅ |
| TC-API-06 | Fallo al guardar auditoría | Verificar atomicidad de `PublicarResultadoAsync` (partido + `RevisionResultado` + `RegistroAuditoria`). | Sin cambios parciales en DB ante error/conflicto. | ✅ SQLite descartable |
| TC-API-07 | API entrega error validación | Enviar un DTO inválido (p. ej. equipos iguales o JSON inválido). | `400` con detalle de error / `ProblemDetails`. | ✅ |

## Verificación integral de la DB local

### CRUD de las 14 entidades

Para cada entidad, verificar crear, leer, actualizar y eliminar (donde aplique) vía API:

- [ ] `Deporte`
- [ ] `Juego`
- [ ] `Usuario`
- [ ] `Competicion`
- [ ] `Temporada`
- [ ] `Equipo`
- [ ] `EquipoTemporada`
- [ ] `Partido`
- [ ] `EventoPartido`
- [ ] `RevisionResultado`
- [ ] `Fuente`
- [ ] `Articulo`
- [ ] `ArticuloDeporte`
- [ ] `RegistroAuditoria`

### Transacciones

- [ ] Publicar resultado: verificar versión + modificar partido + insertar `RevisionResultado` + `RegistroAuditoria` dentro de transacción. Si falla cualquiera, revertir todo.
- [ ] Corregir resultado: misma transacción con motivo de auditoría.

### Concurrencia

- [ ] Dos ediciones simultáneas con la misma `version`: la segunda recibe `409`.
- [ ] La corrección posterior incrementa `version` de forma monótona.

## Cómo ejecutar las verificaciones

### 1. Migraciones y seed

```bash
cd src/Reporteros.Api
dotnet ef database update
```

### 2. API

```bash
dotnet run --project src/Reporteros.Api
# o
dotnet watch --project src/Reporteros.Api
```

### 3. Cliente independiente (curl)

```bash
# Listado de temporadas
curl -s http://localhost:5279/api/v1/temporadas | jq .

# Ficha de competición
curl -s http://localhost:5279/api/v1/competiciones/1 | jq .

# Perfil de equipo con temporadas, partidos y palmarés
curl -s http://localhost:5279/api/v1/equipos/1/perfil | jq .

# Partidos por temporada
curl -s http://localhost:5279/api/v1/partidos/por-temporada/1 | jq .

# Clasificación
curl -s http://localhost:5279/api/v1/temporadas/1/clasificacion | jq .

# Health
curl -s http://localhost:5279/health
```

### 4. Tests automatizados

```bash
dotnet test Reporteros.sln --configuration Release
```

## Registro de evidencias

Cuando se ejecute cada caso, agregar aquí la fecha, el resultado y una captura o fragmento de respuesta relevante.

| Fecha | TC | Resultado | Evidencia |
|---|---|---|---|
| 2026-11-25 | TC-API-04 | `GET /api/v1/equipos` → 30 equipos; `GET /api/v1/partidos/por-temporada/1` → 14 partidos | Respuesta HTTP verificada contra la API local. |
| 2026-11-25 | TC-API-03, 04, 05, 06, 07 | `dotnet test Reporteros.sln --configuration Release` → 14/14 tests verdes | `StandingsServiceTests` (4), `PartidoServiceTests` (3), `HealthEndpointTests` (1), `ApiEndpointsTests` (6). |
| 2026-11-25 | TC-API-04 | `GET /api/v1/equipos/1/perfil` y `/api/v1/competiciones/1` → 200 con DTOs; IDs inexistentes → 404; equipo sin historial → colecciones vacías | `ApiEndpointsTests` ampliado con contrato de perfil y ficha de competición. |
| 2026-11-25 | Gate Web | `dotnet format Reporteros.sln --verify-no-changes` y `dotnet build Reporteros.sln -c Release` → sin cambios/0 errores; `dotnet test Reporteros.sln -c Release` → 15/15 verdes (7 dominio + 8 integración). | Verificación local ejecutada tras cerrar la vertical de equipos. |

### W4 · Cliente HTTP independiente · 2026-12-07

Ejecución desde PowerShell con `curl.exe` contra la API local para TC-API-01/02/04. La comprobación visual de Blazor corresponde a W5. En TC-API-02 el puerto de prueba sin servidor no entrega cuerpo ni código HTTP; `000` es el indicador de curl.

| Caso | Evidencia HTTP de esta ejecución |
|---|---|
| TC-API-01 | `/health` devolvió `200 Healthy` y el listado por temporada devolvió `200` con 32 partidos. |
| TC-API-02 | En un puerto sin API, `curl` devolvió `000` y salió con código `7`. La instancia del equipo siguió disponible. |
| TC-API-03 | La petición anónima devolvió `401` en local. `curl` con rol `visitante` recibió `403` con cuerpo vacío en Kestrel de prueba. |
| TC-API-04 | El listado y la ficha coincidieron en el ID 10, estado `finalizado`, marcador `1–0` y versión `1`. |
| TC-API-05 | `curl` con rol `editor` y versión obsoleta recibió `409` con `{"error":"Conflicto de version: el partido esta en version 1, se envio 0 (409)."}`. El GET siguiente devolvió el mismo partido. |
| TC-API-06 | `curl` recibió `500` tras rechazar el `INSERT` de auditoría mediante un trigger temporal en SQLite. El partido quedó idéntico y los conteos de revisiones y auditoría quedaron en 5 y 9, respectivamente. |
| TC-API-07 | La fecha inválida devolvió `400` con un error para `fecha`. En Kestrel de prueba, `curl` envió JSON malformado al endpoint de creación con rol `editor` y recibió un `ProblemDetails` con `status: 400` y errores en `$` y `dto`. |

#### Comandos ejecutados

```powershell
$base = 'http://localhost:5279'
$ruta = '/api/v1/partidos/por-temporada/1'
curl.exe -sS -w '\nHTTP %{http_code}\n' "$base/health"
curl.exe -sS -o NUL -w 'HTTP %{http_code}\n' "$base$ruta"
$lista = curl.exe -fsS "$base$ruta" | ConvertFrom-Json
"Partidos: $($lista.Count)"
$campos = 'id', 'estado', 'puntosLocal', 'puntosVisitante', 'version'
$lista | Where-Object id -eq 10 | Select-Object $campos | ConvertTo-Json -Compress
curl.exe -fsS "$base/api/v1/partidos/10" | ConvertFrom-Json |
    Select-Object $campos | ConvertTo-Json -Compress
curl.exe -sS --max-time 3 -o NUL -w 'HTTP %{http_code}\n' "http://localhost:59999$ruta"
"curl exit $LASTEXITCODE"
curl.exe -sS -w '\nHTTP %{http_code}\n' -X PUT "$base/api/v1/partidos/10/resultado"
$fechaInvalida = "$base/api/v1/partidos?fecha=no-es-fecha"
curl.exe -sS -w '\nHTTP %{http_code}\n' $fechaInvalida
$env:Logging__EventLog__LogLevel__Default = 'None'
dotnet test Reporteros.sln --no-build --no-restore --nologo
```

#### Captura de consola

```text
Healthy
HTTP 200
HTTP 200
Partidos: 32
{"id":10,"estado":"finalizado","puntosLocal":1,"puntosVisitante":0,"version":1}
{"id":10,"estado":"finalizado","puntosLocal":1,"puntosVisitante":0,"version":1}
curl: (7) Failed to connect to localhost:59999
HTTP 000
curl exit 7
HTTP 401
HTTP 400 — errors.fecha: The value 'no-es-fecha' is not valid.
Reporteros.Domain.Tests.dll: 9 superadas, 0 errores
Reporteros.Api.IntegrationTests.dll: 12 superadas, 0 errores
```

#### Casos con sesión y reversión

El test inicia Kestrel en un puerto dinámico de loopback y usa SQLite en memoria. Llama a `curl` con solicitudes HTTP reales mediante los comandos construidos en `W4EvidenceTests.cs`. La instancia local de MySQL y sus datos quedan fuera de la prueba.

```powershell
dotnet test tests/Reporteros.Api.IntegrationTests/Reporteros.Api.IntegrationTests.csproj --filter FullyQualifiedName~W4EvidenceTests --logger 'console;verbosity=detailed'
```

```text
TC-API-03: HTTP 403; cuerpo vacío: True
TC-API-05: HTTP 409 {"error":"Conflicto de version: el partido esta en version 1, se envio 0 (409)."}
TC-API-06: HTTP 500; partido sin cambios; revisiones 5 → 5; auditorías 9 → 9
TC-API-07: HTTP 400; ProblemDetails con errores de JSON y DTO
Correcto: 1
```
