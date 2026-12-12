# PUNTUACIÓN DETALLADA — REPORTEROS (Monorepo DYDA + Cliente Móvil DDM)

> **Producto:** REPORTEROS — Centro de información deportiva uruguaya.  
> **Materias:** Diseño y Desarrollo de Aplicaciones (DYDA) + Desarrollo de Dispositivos Móviles (DDM).  
> **Objetivo:** rúbrica de puntuación detallada para autoevaluar o guiar la valoración del proyecto antes de la defensa conjunta.  
> **Escala:** cada área tiene un puntaje máximo; el total es 100 puntos.  
> **Ruta:** `C:\Users\juanm\Desktop\PUNTUACION_DETALLADA_REPORTEROS.md`

---

## 1. Esquema de ponderación (total 100 pts)

| Área | Puntaje máximo | % |
|------|----------------|---|
| A. API ASP.NET Core (Backend — DYDA) | 30 pts | 30 % |
| B. Web Blazor (Frontend web — DYDA) | 10 pts | 10 % |
| C. Cliente Móvil Expo + React Native (DDM) | 25 pts | 25 % |
| D. Base de datos y persistencia (EF Core + MySQL) | 10 pts | 10 % |
| E. Seguridad y autenticación (JWT, roles, CORS) | 10 pts | 10 % |
| F. Calidad, pruebas y CI/CD | 10 pts | 10 % |
| G. Documentación, entrega y gobernanza | 5 pts | 5 % |
| **TOTAL** | **100 pts** | **100 %** |

---

## 2. Rúbrica detallada por área

### A. API ASP.NET Core (Backend — 30 pts)

| Subcriterio | Puntaje | Qué se evalúa (evidencia esperada) |
|-------------|---------|------------------------------------|
| A1. Arquitectura en capas | 5 | Separación clara: Controllers → Services → Repositories → EF Core. Los controladores no contienen reglas de negocio ni SQL ad hoc. |
| A2. Contrato API estable | 5 | Prefijo `/api/v1`, DTOs estables (no entidades EF expuestas), camelCase, fechas ISO-8601 UTC, `ProblemDetails` para errores, `version` para concurrencia optimista. |
| A3. Endpoints funcionales | 6 | Todos los endpoints del documento implementados y responden correctamente: catálogo, partidos, clasificaciones, artículos, auth, admin. |
| A4. Códigos de estado HTTP | 4 | Uso correcto de 200/201/204, 400, 401, 403, 404, 409, 429, 500. El 409 se usa para conflictos de versión (concurrencia optimista). |
| A5. Validación de entrada | 4 | Validación en servidor (DTOs con anotaciones o FluentValidation), no solo en el cliente. Rechazo de marcadores negativos, equipo local = visitante, slug duplicado, etc. |
| A6. Migraciones y seed | 3 | Migraciones EF Core versionadas aplicables con `dotnet ef database update`; datos de prueba sembrados (254 filas/14 entidades según doc). |
| A7. Pruebas de contrato | 3 | Existencia de pruebas automatizadas (xUnit + WebApplicationFactory) por endpoint: happy path, 401, 403, 404, 409, serialización. `dotnet test` pasa en verde. |

**Nota máxima A: 30 pts**

---

### B. Web Blazor (Frontend web — 10 pts)

| Subcriterio | Puntaje | Qué se evalúa |
|-------------|---------|---------------|
| B1. Consumo exclusivo por HTTP | 3 | No inyecta `ReporterosDbContext` en componentes Razor. Todo pasa por `ReporterosApiClient` / `HttpClient` tipado. |
| B2. Autorización real en API | 2 | Ocultar menú admin es solo UX; la validación de permisos ocurre en la API. Blazor verifica `/api/v1/auth/me` antes de renderizar formularios protegidos. |
| B3. Estados de UI | 2 | Cada pantalla contempla carga, vacío, error/red y éxito. Skeleton no parpadeante; `prefers-reduced-motion` respetado. |
| B4. Formularios y validación UI | 2 | `EditForm` con validación de cliente en formularios admin; errores HTTP traducidos al usuario. |
| B5. Navegación y rutas | 1 | Rutas definidas (`/`, `/partidos`, `/clasificacion`, `/admin/*`, etc.) funcionales y coherentes con la API. |

**Nota máxima B: 10 pts**

---

### C. Cliente Móvil Expo + React Native (DDM — 25 pts)

| Subcriterio | Puntaje | Qué se evalúa |
|-------------|---------|---------------|
| C1. Stack y dependencias correctas | 3 | Expo SDK 58, React Native 0.88.2, React 19.3.0, TypeScript real (no `^7.0.2`), `expo-secure-store` para JWT, axios con interceptores. `package.json` sin errores de versión. |
| C2. Capa de red centralizada | 4 | Todos los endpoints en `api/endpoints.ts` (sin URLs hardcodeadas en servicios). Interceptor de request inyecta Bearer; interceptor de response maneja 401 (logout) y **409** (conflicto de versión con reintento o alerta al usuario). |
| C3. Autenticación móvil | 4 | `AuthContext` con `login`, `registro`, `logout`, `checkAuth`. Token guardado en `expo-secure-store`. Validación local de expiración del JWT antes de llamar a `/api/v1/auth/me`. Manejo de errores de login/registro con alertas claras. |
| C4. Pantallas y navegación | 4 | Stack público (Login, Registro) + pestañas privadas (Home, Noticias, Torneos, Perfil). Detalles apilados (Artículo, Partido, Torneo). Navegación tipada (`RootStackParamList`). Consistencia entre `mobile/AGENTS.md` y la navegación real (React Navigation o Expo Router, no ambas). |
| C5. Consumo de endpoints públicos | 3 | Listado de competiciones, temporadas, partidos por temporada, clasificación, detalle de partido, listado y detalle de artículos por slug. DTOs TypeScript acordes con la API. |
| C6. Diseño y accesibilidad móvil | 3 | SafeAreaView en todas las pantallas, objetivos táctiles cómodos, fecha/hora en `es-UY`, sin depender de `hover`, colores con contraste WCAG AA, texto alternativo, estados no comunicados solo por color. |
| C7. Funcionalidades móviles declaradas | 2 | Al menos búsqueda de partidos/noticias y detalle de clasificación desde el móvil. Si el alcance es solo lectura, declararlo explícitamente en la documentación para no crear expectativas falsas. |
| C8. Pruebas móviles | 2 | Existencia de pruebas (Jest + React Native Testing Library o similar). `npm test` (o script equivalente) pasa. `tsc --noEmit` sin errores. `expo lint` disponible y ejecutable. |

**Nota máxima C: 25 pts**

---

### D. Base de datos y persistencia (10 pts)

| Subcriterio | Puntaje | Qué se evalúa |
|-------------|---------|---------------|
| D1. Modelo relacional correcto | 3 | Tablas y relaciones según doc: deportes, competiciones, temporadas, equipos, partidos, eventos, revisiones, fuentes, artículos, usuarios, auditoría. |
| D2. Reglas de integridad | 2 | Equipo local ≠ visitante, ambos habilitados en temporada; puntuación no negativa; `unique(slug)`; FK con `ON DELETE RESTRICT` cuando hay historial; `version` entero monotónico. |
| D3. Índices de rendimiento | 2 | Índices en `(temporada_id, programado_en)`, `(estado, publicado_en)`, `(competicion_id, inicio)`. |
| D3. Migraciones versionadas | 3 | Migraciones aplicables en orden; seed consistente y reproducible; credenciales no versionadas (`user-secrets` o variables de entorno). |

**Nota máxima D: 10 pts**

---

### E. Seguridad y autenticación (10 pts)

| Subcriterio | Puntaje | Qué se evalúa |
|-------------|---------|---------------|
| E1. JWT Bearer | 3 | Emisión en `POST /api/v1/auth/login`; valida firma, issuer, audience, expiración. Roles en minúsculas (`visitante`, `editor`, `revisor`, `admin`). |
| E2. Autorización por rol | 3 | `401` cuando falta autenticación; `403` cuando existe identidad pero falta permiso. El autor/editor se deriva del claim `NameIdentifier` del JWT, nunca del ID enviado por el cliente. |
| E3. Rate limiting | 2 | Máximo 9 solicitudes de auth por IP por minuto; `429` con `Retry-After`. |
| E4. Almacenamiento de credenciales | 2 | Contraseñas hasheadas (bcrypt/Argon2). JWT guardado en `expo-secure-store` (móvil) y `sessionStorage` protegido (Blazor). No commitear `appsettings.Development.json` ni connection strings. |

**Nota máxima E: 10 pts**

---

### F. Calidad, pruebas y CI/CD (10 pts)

| Subcriterio | Puntaje | Qué se evalúa |
|-------------|---------|---------------|
| F1. Build backend | 2 | `dotnet build` sin errores. `dotnet format --verify-no-changes` sin cambios pendientes. |
| F2. Pruebas backend | 3 | `dotnet test` en verde. Cobertura de endpoints críticos (auth, partidos, resultados, artículos, admin). |
| F3. Calidad móvil | 2 | `npx tsc --noEmit` sin errores. `npx expo lint` ejecutable y sin errores críticos. `npx expo-doctor` sin problemas de dependencias. |
| F4. CI GitHub Actions | 2 | Workflow que corre formato y compilación Release en cada push/PR. |
| F5. Versionado | 1 | Archivos `VERSION` y `CHANGELOG.md` actualizados y coherentes con los hitos H0–H5. |

**Nota máxima F: 10 pts**

---

### G. Documentación, entrega y gobernanza (5 pts)

| Subcriterio | Puntaje | Qué se evalúa |
|-------------|---------|---------------|
| G1. Documentación completa | 1 | `DOCUMENTACION_REPORTEROS...md` cubre arquitectura, stack, endpoints, BD, requisitos, instalación, calidad, riesgos. |
| G2. Evidencia de demo | 1 | Capturas de pantalla de la app móvil (login, home, noticia, detalle de partido) y de la web Blazor. |
| G3. `.env.example` | 1 | Plantilla de variables de entorno en raíz y en `mobile/` (sin credenciales reales) para que un evaluador externo pueda correr el proyecto. |
| G4. Instrucciones de entrega | 1 | Checklist de entrega revisado; solo un integrante realiza la entrega; correos cargados; defensa conjunta preparada. |
| G5. Consistencia interna | 1 | No hay contradicciones entre documentos, `AGENTS.md`, `package.json` y código real (ej. TypeScript versión, navegación, endpoints). |

**Nota máxima G: 5 pts**

---

## 3. Tabla de resumen (para llevar a la defensa)

| Área | Puntaje obtenido | Puntaje máximo | Observaciones |
|------|------------------|----------------|---------------|
| A. API ASP.NET Core | ____ / 30 | 30 | |
| B. Web Blazor | ____ / 10 | 10 | |
| C. Cliente Móvil | ____ / 25 | 25 | |
| D. Base de datos | ____ / 10 | 10 | |
| E. Seguridad | ____ / 10 | 10 | |
| F. Calidad y CI | ____ / 10 | 10 | |
| G. Documentación | ____ / 5 | 5 | |
| **TOTAL** | **____ / 100** | **100** | |

---

## 4. Umbrales de aprobación (sugerencia del profesor)

| Rango | Calificación | Comentario |
|-------|--------------|------------|
| 90 – 100 | Sobresaliente | Trabajo completo, pruebas evidenciadas, documentación consistente, móvil listo para Expo Go. |
| 75 – 89 | Bueno | Funcional, pero faltan pruebas o detalles de documentación/calidad. |
| 60 – 74 | Regular | Cumple lo mínimo, pero hay defectos relevantes (ej. TypeScript versión errónea, sin pruebas de contrato, móvil sin 409). |
| < 60 | Insuficiente | Faltan entregas críticas, no compila, o el móvil no conecta con la API. |

---

## 5. Qué puntúa más alto en la defensa conjunta (DYDA + DDM)

1. **API-first real:** se demuestra que Blazor y el móvil no tocan MySQL, solo la API.
2. **Concurrencia optimista:** el móvil maneja `409` cuando otro editor modificó un resultado; la API expone `version`.
3. **Pruebas de contrato:** `dotnet test` en verde por cada endpoint (requisito explícito de DYDA).
4. **Calidad móvil:** `tsc --noEmit` limpio, `lint` disponible, pruebas móviles existentes.
5. **Consistencia documental:** lo que dice el MD se ve en el código (no hay `TypeScript 7.0.2` ni navegación contradictoria).

---

## 6. Plan de acción para subir la puntuación (antes de entregar)

```
[ ] Corregir package.json móvil: TypeScript versión real + script lint
[ ] Centralizar todos los endpoints en mobile/src/api/endpoints.ts
[ ] Añadir manejo de 409 en el interceptor axios del móvil
[ ] Añadir validación local de expiración JWT antes de /api/v1/auth/me
[ ] Crear pruebas de contrato en la API (xUnit) y verificar dotnet test
[ ] Crear pruebas móviles (Jest + React Native Testing Library)
[ ] Agregar .env.example en raíz y en mobile/
[ ] Agregar capturas de pantalla de la app y la web
[ ] Revisar consistencia mobile/AGENTS.md vs navegación real
[ ] Actualizar VERSION y CHANGELOG.md
```

---

*Este documento es una rúbrica sugerida para autoevaluación. No reemplaza la rúbrica oficial de las materias DYDA y DDM, pero cubre los puntos que un profesor de API REST, C# y móvil Expo/React Native probablemente valore en la defensa.*