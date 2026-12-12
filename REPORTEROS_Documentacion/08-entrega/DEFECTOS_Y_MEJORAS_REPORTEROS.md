# DEFECTOS Y COSAS A MEJORAR — REPORTEROS (Monorepo DYDA + Cliente Móvil DDM)

> **Producto:** REPORTEROS — Centro de información deportiva uruguaya.  
> **Fuente de análisis:** `DOCUMENTACION_REPORTEROS_MONOREPO_DYDA_DDM_2026.md` comparado contra el código real del repositorio (`src/`, `mobile/`, `docs/`).  
> **Fecha:** 2026-12-11 · **Autor:** análisis del profesor (API REST · C# · Expo/React Native).  
> **Objetivo:** lista de defectos y mejoras que hubieran sido necesarios para una mejor aprobación/valoración en la defensa conjunta (DYDA + DDM).

---

## 1. Resumen ejecutivo

El documento de documentación es **bien estructurado y cubre los pilares obligatorios** (arquitectura API-first, capas, stack, endpoints, BD, requisitos, roadmap, instalación, calidad, riesgos). Sin embargo, al cotejarlo con el código real aparecen **desacuerdos documentación-vs-código, faltantes críticos en el cliente móvil y ausencias de evidencia de calidad** que un profesor de DYDA y uno de DDM probablemente señalen en la defensa.

A continuación se agrupan en: **defectos** (errores o contradicciones que pueden restar puntos) y **mejoras** (recomendaciones para subir el nivel de la entrega).

---

## 2. Defectos encontrados (documentación vs. realidad)

### 2.1 Cliente móvil (DDM)

| # | Defecto | Dónde se ve | Impacto en la valoración |
|---|---------|-------------|--------------------------|
| M-01 | **Versión de TypeScript inexistente**: el doc y `package.json` declaran `"typescript": "^7.0.2"`. TypeScript no tiene versión 7 (en 2026 está en la 5.x). Es probablemente un copy-paste del número de Expo. | `mobile/package.json` línea 30; doc §5.4 | Daña la credibilidad técnica. Un profesor de DDM lo notará al leer `package.json`. |
| M-02 | **Endpoints no centralizados**: el doc implica que `ENDPOINTS` concentra todas las rutas, pero el archivo real solo define `auth` y `articulos`. `deportesService.ts` usa strings hardcodeadas (`/api/v1/competiciones`, etc.). | `mobile/src/api/endpoints.ts` vs `deportesService.ts` | Violación del principio "API como contrato estable": si cambia una ruta, hay que tocar varios archivos. |
| M-03 | **Firmas de `AuthContext` no coinciden con el doc**: el doc describe `login(dto)` y `registro(dto)` con objetos DTO; el código real recibe parámetros sueltos (`email, password` y `nombre, email, password, confirmPassword`). | `mobile/src/context/AuthContext.tsx` vs doc §5.6 | Contradicción entre lo que se dice y lo que se ejecuta. |
| M-04 | **No hay script de lint en `package.json`**: el doc ordena correr `npx expo lint`, pero `package.json` solo tiene `start`, `android`, `ios`, `web`. | `mobile/package.json` scripts | El comando de calidad documentado falla si un evaluador lo copia y pega. |
| M-05 | **Navegación contradictoria con `mobile/AGENTS.md`**: ese archivo instruye usar **Expo Router** (`src/app/`), pero el proyecto usa **React Navigation** (`src/navigation/`). | `mobile/AGENTS.md` vs código real | Confusión arquitectónica; sugiere que el móvil se escribió sin seguir su propia convención. |
| M-06 | **Sin tipo de retorno en navegación anidada**: `RootStackParamList` incluye pantallas internas (`Auth`, `Main`) que no se navegan directamente; `BottomTabParamList` está definido pero no documentado. | `mobile/src/types/index.ts` | Menor, pero indica falta de limpieza en el contrato de navegación. |
| M-07 | **No hay manejo de 409 (conflicto de versión/concurrence)**: la API usa control de versión optimista (`version`) y devuelve `409`; el móvil no tiene lógica para reintentar ni notificar al usuario cuando un resultado fue modificado por otro editor. | `mobile/src/api/index.ts` (solo maneja 401) | Brecha funcional grave para el módulo de resultados, que es el núcleo del obligatorio DYDA. |
| M-08 | **Sin refresh token**: solo se guarda un JWT de acceso. Cuando expira, el móvil cierra sesión en lugar de renovar. | `mobile/src/api/index.ts`, `AuthContext` | Mala experiencia de usuario; no es estándar en apps móviles reales. |
| M-09 | **`checkAuth` llama a `/api/v1/auth/me` en cada montaje**: si el token expiró, genera 401 y logout inmediato. No hay validación local de expiración (JWT decode) antes de llamar al servidor. | `mobile/src/context/AuthContext.tsx` | Llamadas innecesarias al servidor y posible bucle de logout en red lenta. |
| M-10 | **Sin soporte offline ni caché**: todas las consultas van a la red. No hay `AsyncStorage` para cachear competiciones/partidos ni indicador de "sin conexión". | `mobile/src/services/` | Requisito RNF-11 ("usable en conexiones modestas") no está respaldado técnicamente. |
| M-11 | **Faltan funcionalidades declaradas como RF**: búsqueda (RF-19), favoritos (RF-24), creación/edición de artículos y partidos desde el móvil. El móvil es solo lectura. | `mobile/src/screens/` | El doc promete cobertura móvil que el código no entrega. |
| M-12 | **Sin pruebas (tests) del móvil**: no hay archivos `.test.ts` / `.spec.ts`, ni Jest, ni React Native Testing Library, ni Detox. El doc solo menciona `lint`, `tsc`, `expo-doctor`. | `mobile/` | Para DDM, la ausencia de pruebas móviles es una debilidad clara. |

### 2.2 API / Backend (DYDA)

| # | Defecto | Dónde se ve | Impacto |
|---|---------|-------------|---------|
| B-01 | **No se evidencian las pruebas de contrato obligatorias**: el doc exige "por cada endpoint: happy path, validación, 401, 403, 404, 409 y serialización", pero no hay carpeta de tests ni se muestra cuántos tests pasan. | `tests/` (vacía o no evidenciada) | Es el requisito explícito de calidad; si no se demuestra, se asume que no existe. |
| B-02 | **Falta configuración de CORS explícita**: se menciona como riesgo (§12) pero no se documenta qué orígenes están permitidos ni cómo se configura. | `docs/`, `src/Reporteros.Api/` | Un profesor de DYDA preguntará cómo el Blazor y el móvil acceden sin bloqueos de CORS. |
| B-03 | **No hay versiónado de la API más allá del prefijo `/api/v1`**: no hay estrategia de deprecación ni `Accept-Version`. | `docs/` | Menor para un obligatorio, pero es un punto de mejora para "API como contrato estable". |
| B-04 | **No se documenta cómo se rota la credencial histórica de Aiven**: solo se advierte que hay que rotarla. | §12 Riesgos conocidos | Riesgo de seguridad sin plan de mitigación visible. |

### 2.3 Documentación y entrega (transversal)

| # | Defecto | Dónde se ve | Impacto |
|---|---------|-------------|---------|
| T-01 | **No hay archivo `.env.example` en `mobile/`**: el doc dice definir `EXPO_PUBLIC_API_URL` con IP LAN, pero no hay plantilla para que un evaluador la copie. | `mobile/` | Fricción para correr el móvil en otro PC. |
| T-02 | **No hay capturas de pantalla ni evidencia de demo**: no se adjuntan imágenes de la app corriendo, ni de OpenAPI, ni de la DB sembrada. | Repositorio | La defensa se apoya mejor con evidencia visual. |
| T-03 | **No hay diagrama de secuencia** de flujos críticos (login, editorial de noticia, corrección de resultado). | `docs/` | Difícil de explicar oralmente sin apoyo visual. |
| T-04 | **No hay instrucciones de despliegue de producción** (ni API ni móvil a tiendas). Solo ejecución local. | §10 | Para un producto "centro de información", falta el cómo se publica. |
| T-05 | **`CHANGELOG.md` y `VERSION` no se citan como evidencia de entrega**: el doc los menciona pero no los usa para justificar hitos cumplidos. | Raíz del repo | Oportunidad perdida de mostrar trazabilidad. |

---

## 3. Mejoras recomendadas para subir la aprobación/valoración

Estas no son errores, pero elevan la nota si se implementan antes de la entrega.

### 3.1 Cliente móvil (DDM) — prioridad alta

1. **Corregir `package.json`**: cambiar `"typescript": "^7.0.2"` por la versión real instalada (ej. `^5.x`). Corregir también el script `lint` para que exista.
2. **Centralizar todos los endpoints en `endpoints.ts`** y usarlos desde `deportesService.ts`, `articuloService.ts` y `authService.ts`. No dejar URLs hardcodeadas.
3. **Añadir manejo de 409 en el interceptor de axios**: cuando la API devuelve conflicto de versión, mostrar un alert con "El registro fue modificado por otro usuario, refrescá la pantalla".
4. **Añadir validación local de expiración del JWT** (decodificar `exp`) antes de llamar a `/api/v1/auth/me`, evitando llamadas innecesarias y logout prematuro.
5. **Implementar Refresh Token** (o al menos documentar por qué no aplica en este alcance).
6. **Añadir pruebas móviles**: al menos un test de `authService` y uno de navegación con React Native Testing Library + Jest. Instruir `npm test` en el doc.
7. **Añadir caché/offline básico**: guardar la lista de competiciones y partidos en `AsyncStorage` y mostrar un indicador de "sin conexión" cuando falle la red.
8. **Completar funcionalidades móviles declaradas**: al menos búsqueda de partidos/noticias y detalle de clasificación desde el móvil. Si el alcance es solo lectura, decirlo explícitamente en el doc para no crear expectativas falsas.
9. **Añadir `.env.example` en `mobile/`** con `EXPO_PUBLIC_API_URL=http://localhost:5279`.
10. **Unificar la navegación**: o se migra a Expo Router (como dice `mobile/AGENTS.md`) o se actualiza ese archivo para que diga React Navigation. No dejar ambas cosas.

### 3.2 API / Backend (DYDA) — prioridad alta

11. **Añadir pruebas de contrato automatizadas** (xUnit + `Microsoft.AspNetCore.Mvc.Testing`) que cubran happy path, 401, 403, 404, 409 y serialización por endpoint. Incluirlas en `dotnet test`.
12. **Documentar CORS**: qué orígenes están permitidos en desarrollo y producción, y dónde se configura (`Program.cs`).
13. **Añadir `README.md` corto en `mobile/`** con los pasos exactos para un evaluador externo (instalar, definir IP LAN, correr en Expo Go).
14. **Agregar capturas de pantalla** de la app móvil (login, home, noticia, detalle de partido) y de la web Blazor.

### 3.3 Documentación y entrega — prioridad media

15. **Agregar diagramas de secuencia** (login, editorial de noticia, confirmación de resultado con auditoría).
16. **Agregar sección de "Despliegue"**: cómo publicar la API (Azure/AWS/Docker) y cómo generar el build del móvil (EAS o `expo build`).
17. **Usar `CHANGELOG.md` y `VERSION`** como evidencia de los hitos H0–H5 cumplidos en la defensa.
18. **Agregar archivo `.env.example` en la raíz** con ejemplo de connection string (sin credenciales reales).
19. **Agregar checklist de entrega** (ver §4) para repasar antes de subir al repo.

---

## 4. Checklist de entrega (para repasar antes de defender)

```
[ ] dotnet build      → sin errores
[ ] dotnet test       → pruebas de contrato pasan (happy, 401, 403, 404, 409)
[ ] dotnet format --verify-no-changes → sin cambios de formato
[ ] npm install (mobile) → sin errores
[ ] npx tsc --noEmit (mobile) → sin errores de tipos
[ ] Expo Go abre la app y carga login + home
[ ] Cambiar IP LAN en EXPO_PUBLIC_API_URL funciona desde celular físico
[ ] Login y registro funcionan contra la API real
[ ] Detalle de noticia y detalle de partido cargan datos
[ ] No hay credenciales commiteadas (bin/, obj/, appsettings.Development.json)
[ ] VERSION y CHANGELOG.md actualizados
[ ] Capturas de pantalla de la app y la web incluidas en el repo o en la presentación
[ ] mobile/AGENTS.md coincide con la navegación real (React Navigation o Expo Router)
[ ] package.json tiene script de lint y versión real de TypeScript
```

---

## 5. Conclusión del profesor

El proyecto tiene **buenos cimientos**: arquitectura limpia separada por capas, API como contrato estable, JWT seguro en el móvil, navegación por pestañas y stack, y diseño pensado para Uruguay (`es-UY`, deportes locales).

Los puntos que más pueden restar en la valoración son:
1. **La inconsistencia TypeScript 7.0.2** (parece descuido).
2. **La falta de pruebas de contrato evidenciadas** (es requisito explícito de DYDA).
3. **El móvil sin manejo de 409 ni pruebas propias** (debilita la parte DDM).
4. **La navegación contradictoria entre `mobile/AGENTS.md` y el código**.

Si se corrigen estos cuatro ítems antes de la entrega, la defensa queda mucho más sólida y se ve un trabajo terminado, no solo documentado.

---

*Fin del informe. Este archivo es complementario a `DOCUMENTACION_REPORTEROS_MONOREPO_DYDA_DDM_2026.md` y no lo reemplaza.*