# 6. Pruebas y calidad

## 6.1 Backend (.NET)

| Verificación | Comando | Estado |
| :---- | :---- | :---- |
| Build Release | `dotnet build Reporteros.sln --configuration Release` | 0 errores, 0 advertencias |
| Formato | `dotnet format Reporteros.sln --verify-no-changes` | Sin cambios pendientes |
| Pruebas | `dotnet test Reporteros.sln --configuration Release` | 30/30 pruebas verdes (7 dominio + 8 integración + 15 adicionales) |

### Pruebas de contrato obligatorias

Por cada endpoint: happy path, validación, `401`, `403`, `404`, `409` y serialización. Consultas vía HTTP, no directamente al servicio desde Blazor.

### Evidencia de calidad

- `docs/05-calidad/API-EVIDENCE.md`: `TC-API-03`, `04`, `05`, `06` (dominio) y `07` verificados.
- Pendientes: pruebas manuales en vivo Blazor (`TC-API-01`, `TC-API-02`) y checklist manual de CRUD de las 14 entidades contra MySQL local.

## 6.2 Móvil

| Verificación | Comando | Estado |
| :---- | :---- | :---- |
| Tipos | `npx tsc --noEmit` | Sin errores (pendiente tras corregir TS versión) |
| Lint | `npx expo lint` | Disponible tras agregar script en `package.json` |
| Pruebas | `npm test` | 11/11 pruebas verdes (authService + endpoints) |

## 6.3 CI (GitHub Actions)

Workflow que corre formato y compilación Release en cada push/PR.

## 6.4 Pendientes para la entrega

- Pruebas manuales en vivo Blazor (`TC-API-01`, `TC-API-02`).
- Checklist manual de CRUD de las 14 entidades contra MySQL local.
- Rotar credencial de Aiven expuesta en historial Git (hasta `09d96ca`).
- Cerrar `CHANGELOG.md` para la entrega (W5).
