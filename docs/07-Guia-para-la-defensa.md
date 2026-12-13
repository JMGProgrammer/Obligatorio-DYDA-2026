# 7. Guía para la defensa

## 7.1 Objetivo

La defensa conjunta (DYDA + DDM) debe demostrar que el grupo comprende la arquitectura API-first, las decisiones adoptadas y el comportamiento del sistema. No es suficiente ejecutar las opciones; cada integrante debe poder explicar qué sucede internamente.

## 7.2 Presentación sugerida

### Parte 1 — Problema y modelo

Explicar brevemente:
- qué necesidad tiene REPORTEROS;
- por qué la arquitectura es API-first;
- quién consume la API (Blazor y móvil);
- por qué Blazor y el móvil no tocan MySQL.

### Parte 2 — Arquitectura

Mostrar el diagrama de capas y explicar:
- `Api/Controllers` — HTTP, auth, mapeo DTO, status codes.
- `Api/Services` — casos de uso, validaciones, políticas de publicación.
- `Api/Repositories` — acceso a datos con EF Core.
- `Reporteros.Web` — consumidor de la API por HTTP/JSON.
- `mobile/` — consumidor de la misma API por HTTP/JSON.

### Parte 3 — Demostración

Orden recomendado:
1. Login y registro contra la API real.
2. Consulta pública de competiciones, partidos y noticias (web y móvil).
3. Ficha de partido y clasificación.
4. Panel admin: crear competición, partido, artículo.
5. Publicación y corrección de resultado con auditoría.
6. JWT: derivar autor/editor del claim `NameIdentifier`.

### Parte 4 — Preguntas y respuestas sugeridas

| Pregunta | Respuesta clave |
| :---- | :---- |
| ¿Por qué API-first? | Para que Blazor y móvil compartan un contrato estable sin duplicar reglas de negocio. |
| ¿Dónde viven las reglas de negocio? | Detrás de la API, en Servicios y Repositorios. |
| ¿Cómo se autentica el móvil? | JWT Bearer guardado en `expo-secure-store`, enviado en header `Authorization`. |
| ¿Quién es el autor de un artículo? | Se deriva del claim `NameIdentifier` del JWT, nunca del ID enviado por el cliente. |
| ¿Qué pasa si dos editores corrigen un resultado al mismo tiempo? | Control de versión optimista con campo `version`; la API devuelve `409` en conflicto. |
| ¿El móvil toca MySQL? | No. Solo consume la API por HTTP/JSON. |

## 7.3 Checklist de entrega (para repasar antes de defender)

```
[ ] dotnet build → sin errores
[ ] dotnet test → pruebas pasan en verde
[ ] dotnet format --verify-no-changes → sin cambios de formato
[ ] npm install (mobile) → sin errores
[ ] npx tsc --noEmit (mobile) → sin errores de tipos
[ ] Expo Go abre la app y carga login + home
[ ] Cambiar IP LAN en EXPO_PUBLIC_API_URL funciona desde celular físico
[ ] Login y registro funcionan contra la API real
[ ] Detalle de noticia y detalle de partido cargan datos
[ ] No hay credenciales commiteadas (bin/, obj/, appsettings.Development.json)
[ ] VERSION y CHANGELOG.md actualizados
[ ] Capturas de pantalla de la app y la web incluidas
[ ] mobile/AGENTS.md coincide con la navegación real (React Navigation)
[ ] package.json tiene script de lint y versión real de TypeScript
[ ] Correos reales en ENTREGA_REPORTEROS_DDM_DYDA_2026.md
[ ] Localidad marcada (Rosario / Colonia) en ENTREGA_REPORTEROS_DDM_DYDA_2026.md
```

## 7.4 Riesgos conocidos

- CORS afecta principalmente a clientes web de navegador; no sustituye auth.
- El móvil necesita una URL accesible desde el dispositivo (no `localhost` del PC).
- Expo Go solo incluye módulos nativos bundled; tras agregar librería nativa se necesita development build.
- Credencial histórica de Aiven expuesta en historial: rotar en proveedor.
