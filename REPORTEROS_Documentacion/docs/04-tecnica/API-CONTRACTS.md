# API-CONTRACTS | DTO y compatibilidad de clientes

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> **Stack confirmado por el equipo:** ASP.NET Core Web API (C#) · MySQL · Blazor Web App (.NET) · Expo + React Native (Expo Go) vía HTTP/JSON.
> Estado: especificación de trabajo; validar exigencias específicas con la docencia.

## Contrato externo central
La Web Blazor y el móvil futuro deben recibir **la misma estructura JSON**, sin filtrar modelos EF ni depender de componentes Razor.

### MatchSummaryDto (ejemplo)
```json
{
  "id": 42,
  "sport": {"id": 1, "slug": "futbol", "name": "Fútbol"},
  "competition": {"id": 4, "name": "Competencia de demostración"},
  "scheduledAt": "2026-10-30T20:00:00Z",
  "status": "finished",
  "home": {"id": 100, "name": "Equipo A", "score": 2},
  "away": {"id": 101, "name": "Equipo B", "score": 1},
  "source": {"label": "Carga editorial de prueba", "verified": false},
  "updatedAt": "2026-10-30T22:30:00Z",
  "version": 3
}
```
Datos enteramente **ficticios**; no son resultados oficiales.

### EquipoPerfilDTO (implementado en `/api/v1/equipos/{id}/perfil`)

```json
{
  "id": 1,
  "nombre": "Peñarol",
  "slug": "penarol",
  "region": "Montevideo",
  "urlLogo": null,
  "titulos": [
    {
      "competicionId": 1,
      "competicionNombre": "Campeonato Uruguayo",
      "temporadaId": 1,
      "temporadaEtiqueta": "2026",
      "deporteNombre": "Fútbol",
      "puntos": 45
    }
  ],
  "temporadas": [],
  "partidos": []
}
```

`titulos` incluye solo campeones de temporadas `finalizada` que lideran la clasificación con puntos positivos; el desempate de la tabla es puntos, diferencia de goles, goles a favor e ID de equipo. `temporadas` y `partidos` están ordenados por fecha descendente. Un ID inexistente devuelve `404`.

### PagedResponse<T>
```json
{"items": [], "page": 1, "pageSize": 20, "totalItems": 0}
```

### ProblemDetails ilustrativo
```json
{"type":"https://httpstatuses.com/409","title":"Conflicto de versión","status":409,"detail":"El registro cambió desde su última lectura.","traceId":"example"}
```

## Política de compatibilidad
- Agregar campos opcionales sin romper clientes previos.
- No renombrar ni modificar semántica de campos en `/v1`.
- Si cambia contrato de modo incompatible, negociar `/api/v2`.
- Nunca interpretar `0` como dato desconocido: para marcador no informado, usar `null` y `status` apropiado.
- Clientes deben manejar propiedades opcionales, estados desconocidos y `429/503` con reintentos limitados.

## Catálogos compartidos
Los estados de partidos son `programado`, `en_juego`, `provisional`, `finalizado`, `publicado`, `aprobado`, `corregido`, `suspendido` y `cancelado`. Los marcadores provisionales no suman a la tabla. La publicación exige los dos marcadores y las correcciones exigen `motivo`. En BO3, por ejemplo, un marcador oficial de `3–1` queda fuera de la clasificación. La agenda por `fecha` usa el día de Uruguay.

Las crónicas recorren `borrador` → `en_revision` → `aprobado` → `publicado`. Un revisor puede elegir `rechazado` con motivo. El archivo conserva la nota y la retira de la consulta pública. Crear y editar requieren `deporteIds`, `slug`, `titulo`, `resumen` y `cuerpo`. Para decidir una revisión enviar `aprobar`, `version` y, para rechazar, `motivo`.

La autenticación y el registro comparten un máximo de nueve solicitudes por IP en una ventana fija de un minuto. La siguiente solicitud recibe `429` y puede incluir `Retry-After`.

`reglasJson` en temporadas acepta `puntosVictoria`, `puntosEmpate` y `puntosDerrota` como enteros de 0 a 100. La tabla usa los valores de la disciplina para los campos omitidos. Las copas y eliminatorias no generan tabla de liga.

## Pruebas de contrato
Capturar esquema OpenAPI y validar: Serialización, compatibilidad con `Reporteros.Web` y consumidor de demostración independiente (curl/Postman). El cliente móvil futuro puede incorporar pruebas automáticas basadas en OpenAPI.
