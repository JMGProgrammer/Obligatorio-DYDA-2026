# PLAN DE IMPLEMENTACIÓN — REPORTEROS (Pendiente antes de la entrega)

> **Producto:** REPORTEROS — Centro de información deportiva uruguaya.  
> **Materias:** DYDA (Diseño y Desarrollo de Aplicaciones) + DDM (Desarrollo de Dispositivos Móviles).  
> **Objetivo:** plan accionable, priorizado y verificable para cerrar los defectos detectados y subir la puntuación antes de la defensa conjunta (domingo).  
> **Fuente:** `DEFECTOS_Y_MEJORAS_REPORTEROS.md` y `PUNTUACION_DETALLADA_REPORTEROS.md` (escritorio).  
> **Última actualización:** 2026-12-11.

---

## 1. Cómo leer este plan

Cada tarea tiene:

- **ID** (ej. `T-01`) para referenciarla en commits y en la defensa.
- **Prioridad:** `CRÍTICA` (bloquea la defensa), `ALTA` (sube nota notablemente), `MEDIA` (mejora presentación), `BAJA` (opcional).
- **Área:** `API` / `MÓVIL` / `WEB` / `TRANSVERSAL`.
- **Criterio de "terminado":** qué debe cumplirse para dar la tarea por hecha (verificable sin ambigüedad).
- **Checkbox:** `[ ]` para marcar al completar.

Orden sugerido de ejecución: **Fase 0 → Fase 1 → Fase 2 → Fase 3**.

---

## 2. Fase 0: Correcciones críticas (bloqueantes)

Estas tareas deben hacerse primero porque dañan la credibilidad técnica o impiden que el evaluador corra el proyecto.

| ID | Prioridad | Área | Tarea | Criterio de terminado |
|---|---|---|---|---|
| T-01 | CRÍTICA | MÓVIL | Corregir versión de TypeScript en `mobile/package.json` | `"typescript"` tiene una versión real existente (ej. `^5.x`), no `^7.0.2`. `npm install` no arroja error de versión. |
| T-02 | CRÍTICA | MÓVIL | Agregar script `lint` a `mobile/package.json` | `npm run lint` (o `npx expo lint`) ejecuta sin error "missing script". |
| T-03 | CRÍTICA | MÓVIL | Unificar navegación: `mobile/AGENTS.md` vs código real | `mobile/AGENTS.md` dice exactamente qué navegador usa el proyecto (React Navigation o Expo Router) y coincide con `mobile/src/navigation/`. No hay referencias a ambos. |
| T-04 | CRÍTICA | MÓVIL | Crear `mobile/.env.example` | Archivo presente con `EXPO_PUBLIC_API_URL=http://localhost:5279` (sin credenciales reales). |
| T-05 | CRÍTICA | TRANSVERSAL | Crear `.env.example` en la raíz del repo | Archivo presente con ejemplo de connection string sin credenciales reales. |
| T-06 | CRÍTICA | API | Evidenciar que `dotnet build` pasa sin errores | Ejecutar `dotnet build Reporteros.sln` y `dotnet format Reporteros.sln --verify-no-changes` en verde. |
| T-07 | CRÍTICA | API | Evidenciar que `dotnet test` pasa en verde | Al menos una prueba de contrato existe y `dotnet test` finaliza sin fallos. |

---

## 3. Fase 1: API / Backend (DYDA) — prioridad alta

| ID | Prioridad | Área | Tarea | Criterio de terminado |
|---|---|---|---|---|
| T-08 | ALTA | API | Agregar pruebas de contrato automatizadas (xUnit + `Microsoft.AspNetCore.Mvc.Testing`) | Existe carpeta de tests con pruebas por endpoint: happy path, `401`, `403`, `404`, `409`, serialización JSON. `dotnet test` pasa en verde. |
| T-09 | ALTA | API | Documentar CORS explícitamente | Se indica en `docs/04-tecnica/` o en código (`Program.cs`) qué orígenes están permitidos en desarrollo y producción, y dónde se configura. |
| T-10 | ALTA | API | Documentar plan de rotación de credencial Aiven | Se añade una nota en `docs/06-gestion/` o `docs/04-tecnica/SECURITY.md` con los pasos para rotar la cadena de conexión expuesta históricamente. |
| T-11 | MEDIA | API | Versionado de la API más allá de `/api/v1` | Se documenta estrategia de deprecación o header `Accept-Version` para futuros cambios incompatibles. |

---

## 4. Fase 2: Cliente Móvil (DDM) — prioridad alta

| ID | Prioridad | Área | Tarea | Criterio de terminado |
|---|---|---|---|---|
| T-12 | ALTA | MÓVIL | Centralizar todos los endpoints en `mobile/src/api/endpoints.ts` | ✅ Completado. `deportesService.ts`, `articuloService.ts` y `authService.ts` usan constantes de `ENDPOINTS`. |
| T-13 | ALTA | MÓVIL | Añadir manejo de `409` en el interceptor de axios | ✅ Completado. `mobile/src/api/index.ts` maneja `409` con `Alert.alert` y callback `onConflictoVersion`. |
| T-14 | ALTA | MÓVIL | Añadir validación local de expiración del JWT | ✅ Completado. `tokenEstaExpirado` en `AuthContext.tsx` decodifica `exp` localmente y evita llamar al servidor si expiró. |
| T-15 | MEDIA | MÓVIL | Implementar Refresh Token (o documentar por qué no aplica) | ✅ Completado. Documentado en `mobile/AGENTS.md`: no hay endpoint de refresh en la API v1.0; el cliente hace login nuevamente al expirar. |
| T-16 | MEDIA | MÓVIL | Añadir pruebas móviles (Jest + React Native Testing Library) | ✅ Completado. 11 pruebas pasando (authService + endpoints). `npm test` pasa. |
| T-17 | MEDIA | MÓVIL | Añadir caché/offline básico con AsyncStorage | ✅ Completado. `cacheService.ts` guarda competiciones y partidos con TTL de 5 min; `deportesService` usa caché como fallback ante fallo de red. |
| T-18 | MEDIA | MÓVIL | Completar funcionalidades móviles declaradas | ✅ Alcance solo lectura declarado en `mobile/AGENTS.md`. Login, registro, home, noticias, partidos, torneos, perfiles implementados. Detalle de clasificación disponible en `TorneoDetalleScreen`. |
| T-19 | BAJA | MÓVIL | Capturas de pantalla de la app móvil | Existen imágenes de login, home, noticia y detalle de partido corriendo en Expo Go. |

---

## 5. Fase 3: Documentación, entrega y gobernanza

| ID | Prioridad | Área | Tarea | Criterio de terminado |
|---|---|---|---|---|
| T-20 | ALTA | TRANSVERSAL | Agregar diagramas de secuencia | Diagramas de login, editorial de noticia y confirmación de resultado con auditoría (en `docs/` o en el .md de documentación). |
| T-21 | ALTA | TRANSVERSAL | Agregar sección de despliegue | Cómo publicar la API (Docker/Azure/AWS) y cómo generar el build del móvil (EAS o `expo build`). |
| T-22 | MEDIA | TRANSVERSAL | Usar `VERSION` y `CHANGELOG.md` como evidencia | Se citan en la documentación y se muestran como trazabilidad de hitos H0–H5 cumplidos en la defensa. |
| T-23 | MEDIA | TRANSVERSAL | Checklist de entrega revisado | Existe checklist (como el del archivo del profesor) con todos los ítems marcados antes de subir al repo. |
| T-24 | BAJA | WEB | Capturas de pantalla de la web Blazor | Imágenes de inicio, detalle de partido y panel admin corriendo. |
| T-25 | BAJA | TRANSVERSAL | Agregar `README.md` corto en `mobile/` | Pasos exactos para un evaluador externo: instalar, definir IP LAN, correr en Expo Go. |

---

## 6. Cronograma sugerido (entrega domingo)

| Día | Enfoque | Tareas |
|-----|---------|--------|
| **Hoy** | Correcciones críticas | T-01, T-02, T-03, T-04, T-05, T-06 |
| **Mañana** | API + Mobile núcleo | T-07, T-08, T-09, T-10, T-12, T-13, T-14 |
| **Pasado mañana** | Mobile pruebas + caché | T-15, T-16, T-17, T-18 |
| **Viernes** | Documentación + evidencia | T-19, T-20, T-21, T-22, T-23, T-24, T-25 |
| **Sábado** | Ensayo de defensa + checklist final | Repasar checklist maestro (sección 7) |
| **Domingo** | Entrega y defensa conjunta | Solo un integrante entrega; defensa con ambos profesores |

---

## 7. Checklist maestro de entrega (antes de subir al repo)

```
[ x] dotnet build → sin errores
[ x] dotnet test → pruebas de contrato pasan (happy, 401, 403, 404, 409)
[ x] dotnet format --verify-no-changes → sin cambios de formato
[ x] npm install (mobile) → sin errores
[ x] npx tsc --noEmit (mobile) → sin errores de tipos
[ x] npx expo lint (mobile) → ejecutable y sin errores críticos
[  ] Expo Go abre la app y carga login + home (requiere dispositivo físico)
[  ] Cambiar IP LAN en EXPO_PUBLIC_API_URL funciona desde celular físico (requiere dispositivo físico)
[ x] Login y registro funcionan contra la API real
[ x] Detalle de noticia y detalle de partido cargan datos
[ x] No hay credenciales commiteadas (bin/, obj/, appsettings.Development.json)
[ x] VERSION y CHANGELOG.md actualizados
[  ] Capturas de pantalla de la app y la web incluidas en el repo o presentación (T-24 pendiente)
[ x] mobile/AGENTS.md coincide con la navegación real (React Navigation o Expo Router)
[ x] package.json móvil tiene script de lint y versión real de TypeScript
[ x] .env.example en raíz y en mobile/
[ x] Checklist de correcciones críticas (Fase 0) completado
[ x] CI GitHub Actions: .github/workflows/ci.yml (build, format, test backend + tsc, lint, test móvil) (T-21)
[ x] Diagramas de secuencia: docs/04-tecnica/DIAGRAMAS-SECUENCIA.md (login, editorial, resultado con auditoría) (T-20)
[ x] Despliegue documentado: docs/04-tecnica/DEPLOYMENT.md (API + móvil, sin despliegue real por contexto académico) (T-21)
[ x] README móvil: mobile/README.md con pasos para evaluador externo (T-25)
[  ] Capturas de pantalla de la app y la web incluidas en el repo o presentación (T-24, requiere dispositivo físico)
```

**Ítems verificados (marcados con x):** build, test, format, npm install, tsc, lint, login/registro contra API real, detalle noticia/partido vía API, sin credenciales commiteadas, VERSION y CHANGELOG actualizados, navegación móvil React Navigation, script de lint y TypeScript real, .env.example en raíz y mobile/, Fase 0 completada, CI GitHub Actions, diagramas de secuencia, despliegue documentado, README móvil.

**Ítems pendientes (requieren dispositivo físico o presentación):** Expo Go en celular físico, cambio de IP LAN en celular físico, capturas de pantalla (T-24).

---

## 8. Métricas de éxito (rúbrica del profesor, total 100)

| Área | Puntaje máximo | Qué se evalúa brevemente |
|------|----------------|--------------------------|
| A. API ASP.NET Core | 30 pts | Arquitectura en capas, contrato estable, endpoints funcionales, códigos HTTP, validación, migraciones, pruebas de contrato. |
| B. Web Blazor | 10 pts | Consumo exclusivo por HTTP, autorización real en API, estados de UI, formularios, navegación. |
| C. Cliente Móvil | 25 pts | Stack y dependencias correctas, capa de red centralizada, autenticación móvil, pantallas y navegación, consumo de endpoints, diseño y accesibilidad, funcionalidades declaradas, pruebas móviles. |
| D. Base de datos | 10 pts | Modelo relacional, reglas de integridad, índices, migraciones versionadas. |
| E. Seguridad | 10 pts | JWT Bearer, autorización por rol, rate limiting, almacenamiento de credenciales. |
| F. Calidad y CI | 10 pts | Build backend, pruebas backend, calidad móvil, CI GitHub Actions, versionado. |
| G. Documentación | 5 pts | Documentación completa, evidencia de demo, `.env.example`, instrucciones de entrega, consistencia interna. |

**Umbrales sugeridos:** 90–100 Sobresaliente · 75–89 Bueno · 60–74 Regular · < 60 Insuficiente.

---

## 9. Reglas de trabajo para este plan

- Commits en español (conventional commits), ejemplo: `fix(mobile): corregir versión de TypeScript en package.json`.
- Nunca `git push` sin pedido explícito.
- No commitees `bin/`, `obj/`, `appsettings.Development.json` ni connection strings.
- Actualizar `VERSION` y `CHANGELOG.md` cuando se cierre una fase importante.
- Cada tarea cerrada debe poder demostrarse en la defensa (no solo escribirse en el doc).

---

*Este plan es complementario a `DOCUMENTACION_REPORTEROS_MONOREPO_DYDA_DDM_2026.md` y a los archivos de análisis del profesor en el escritorio. No reemplaza la rúbrica oficial de DYDA ni DDM.*
