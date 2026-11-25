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
| Tests de integración y dominio | ✅ | `Reporteros.Domain.Tests` (7/7) y `Reporteros.Api.IntegrationTests` (8/8) verdes en `Release` con SQLite in-memory. |
| Cliente HTTP independiente | ✅ | `ApiEndpointsTests` (`WebApplicationFactory`) y verificación `TC-API-04` cubren DTOs públicos, auth, 403, 409 y 400. |
| Verificación integral DB | ⏳ | Transacciones y concurrencia verificadas en tests; falta checklist manual de CRUD completo de las 14 entidades contra MySQL local. |

## Matriz TC-API-01..07

| ID | Prueba | Comando / procedimiento | Esperado | Estado |
|---|---|---|---|---|
| TC-API-01 | Blazor lista partidos con API online | `GET /api/v1/partidos/por-temporada/1` con API levantada; verificar respuesta desde Blazor. | 200 con JSON; Blazor renderiza sin consulta MySQL directa. | ⏳ |
| TC-API-02 | API detenida | Detener la API y cargar una página de partidos en Blazor. | Mensaje recuperable; no hay fallback a DB. | ⏳ |
| TC-API-03 | Editor sin permiso llama PUT directo | `PUT /api/v1/partidos/1/resultado` con token de rol `visitante` o sin permiso. | 403. | ✅ |
| TC-API-04 | Móvil simulado llama GET | `curl`/Postman/`HttpClient` con el mismo DTO que consume Blazor. | 200 con mismo DTO; ID, estado y marcador coinciden. | ✅ |
| TC-API-05 | Corrección versión antigua | `PUT /api/v1/partidos/{id}/resultado` con `version` desactualizada. | 409 sin pérdida de datos. | ✅ |
| TC-API-06 | Fallo al guardar auditoría | Verificar atomicidad de `PublicarResultadoAsync` (partido + `RevisionResultado` + `RegistroAuditoria`). | Sin cambios parciales en DB ante error/conflicto. | ✅ (dominio) |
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
