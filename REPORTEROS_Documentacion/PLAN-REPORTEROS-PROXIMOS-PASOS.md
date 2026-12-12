# PLAN — Próximas features de la web (para Codex)

> **Fecha:** 2026-12-07 · **Entrega del obligatorio: domingo**
> **Base:** verificado en `main = 676bfef` (build 0 errores, 21/21 tests, `dotnet format` limpio)
> **Cómo se trabaja:** tandas de **5 ítems**. Se ejecuta una tanda completa, se versiona y se reporta. Recién después se aprueba la siguiente.

---

## 0. Estado de partida (verificado, no repetir)

- ✅ GATE API, migraciones (5), seed, JWT, W4 con evidencia, alcance de la simulación documentado.
- ✅ Web con: portada, partidos, clasificación, competiciones, equipos, noticias, fichas, login, 404/500 y panel admin (crear artículo, publicar, crear competición, crear partido, publicar resultado, simulación).
- ✅ Skeletons de carga, búsqueda **local** en los 4 listados, sesión persistente.
- ❌ Pendiente del plan anterior: **P0-3 `/admin` server-side**, **P0-4 rate limit en login**.
- ❌ La API no expone `PUT`/`DELETE` (salvo resultado de partido y config de simulación).
- ❌ `/admin` no tiene página índice ni tablero de pendientes.

---

## TANDA 1 — Seguridad + lo que más se ve en la demo

### 1. Autorización server-side en `/admin` (P0-3)
- **Qué:** todas las páginas de `src/Reporteros.Web/Components/Pages/Admin/` deben validar **rol** (no solo sesión) antes de renderizar, con el patrón que ya usa `Simulacion.razor` (`Tokens.Rol != "admin"` → redirect). Aplicar el rol correcto por página: `admin`, `editor`, `revisor`.
- **Archivos:** `Pages/Admin/*.razor`, posible guard en `Components/`.
- **Verificación:** en ventana anónima y con sesión `visitante`/`editor`, abrir cada `/admin/*` → redirige sin pintar el formulario.
- **Terminado cuando:** ninguna ruta `/admin/*` renderiza sin el rol adecuado, con evidencia por pantalla.

### 2. Rate limit en `login` (P0-4)
- **Qué:** `AddRateLimiter` + `app.UseRateLimiter()` en la API, política por IP sobre `POST /api/v1/auth/login` (p. ej. 10 intentos/min).
- **Archivos:** `src/Reporteros.Api/Program.cs`, `docs/04-tecnica/API-CONTRACTS.md`.
- **Verificación:** 11 intentos seguidos → el 10º o 11º devuelve `429`.
- **Terminado cuando:** probado con curl, documentado en el contrato, y la web muestra un mensaje claro (no un error crudo) al recibir 429.

### 3. Búsqueda global
- **Qué:** `GET /api/v1/busqueda?q=...` que devuelva artículos, equipos, partidos y competiciones (top N por tipo, sin SQL crudo: siempre LINQ/EF). En la web, una caja en el nav que lleve a `/buscar?q=...` con resultados agrupados por tipo y enlaces a las fichas.
- **Archivos:** `Controllers/BusquedaController.cs` (+ DTOs), `Components/Pages/Buscar.razor`, `NavMenu.razor`, `API-CONTRACTS.md`.
- **Verificación:** `curl "http://localhost:5279/api/v1/busqueda?q=nacional"` devuelve los 4 tipos; en la web, buscar "Peñarol" muestra noticias, equipo, partidos y competición enlazables.
- **Terminado cuando:** funciona con `q` vacío (devuelve vacío, no error), con caracteres raros y con la búsqueda local de los listados intacta.

### 4. Índice del panel admin (`/admin`)
- **Qué:** página `Admin/Index.razor` con tablero de pendientes: borradores de artículos, partidos sin publicar resultado, temporadas activas y acceso directo a cada acción. Leer de endpoints existentes (agregar `GET` de listado solo si falta).
- **Archivos:** `Pages/Admin/Index.razor`, `NavMenu.razor`, `wwwroot/app.css`.
- **Verificación:** con sesión `editor` llega a `/admin` desde el nav y ve los pendientes reales de la DB.
- **Terminado cuando:** `/admin` es la puerta de entrada y ningún botón lleva a una pantalla vacía.

### 5. Edición y borrado de artículos
- **Qué:** `PUT /api/v1/admin/articulos/{id}` y `DELETE /api/v1/admin/articulos/{id}` (roles `admin,editor`, validación de estado, auditoría si aplica), más las páginas web de edición y borrado con confirmación.
- **Archivos:** `ArticulosController.cs`, `ArticuloService`, `DTOs`, `Pages/Admin/ArticulosEditar.razor`, tests de integración.
- **Verificación:** crear → editar → publicar → borrar un artículo desde la web; `dotnet test` cubre los nuevos endpoints.
- **Terminado cuando:** el CRUD de artículos está completo y testeado (hoy solo existe crear + publicar).

---

## TANDA 2 — Robustez y experiencia

### 6. Filtros y paginación en la URL
- **Qué:** partidos, noticias, equipos y competiciones mantienen filtros y página en el query string (`/partidos?deporte=futbol&page=2`), para poder compartir el enlace y navegar con atrás/adelante.
- **Verificación:** copiar la URL en otra pestaña y que reproduzca el mismo estado; `atrás` no pierde el filtro.

### 7. Estados de error uniformes en la web
- **Qué:** manejo único de 401 (volver a login), 403 (mensaje "sin permiso"), 404, 429 y 500 en `ReporterosApiClient`; reintentar cuando tenga sentido; nada de errores crudos en pantalla.
- **Verificación:** cortar la API y recargar → pantalla de error clara; sesión expirada → redirect a `/login`.

### 8. Edición de equipos y competiciones
- **Qué:** `PUT`/`DELETE` en la API + páginas admin, con las mismas reglas de rol y auditoría. Restringir `DELETE` donde haya historial (`ON DELETE RESTRICT` ya existe en el DER).
- **Verificación:** editar nombre/logo de un equipo y renombrar una competición desde la web; intentar borrar una con partidos → rechazo con mensaje claro.

### 9. Gestión de usuarios y roles (admin)
- **Qué:** `GET/PUT /api/v1/admin/usuarios` (listar, cambiar rol, desactivar) + página `Admin/Usuarios.razor`. Solo `admin`. Nunca exponer hashes.
- **Verificación:** un `admin` cambia el rol de un usuario y ese usuario ve/ve menos pantallas en el siguiente request.
- **Terminado cuando:** no hay endpoint que devuelva `PasswordHash`.

### 10. Accesibilidad y teclado
- **Qué:** navegación completa con teclado, foco visible, `aria-*` en listados/tablas, labels en todos los inputs, contraste del tema oscuro, respeto de `prefers-reduced-motion` (ya hay un precedente en los skeletons).
- **Verificación:** recorrer portada → partidos → ficha → login solo con Tab/Enter; sin traps de foco.

---

## TANDA 3 — Solo si queda margen (línea de corte: sábado)

### 11. Estadísticas detalladas (P1 del backlog)
Volumen por disciplina, goles/puntos por equipo, tabla de local/visitante.

### 12. Rendimiento
`loading="lazy"` en escudos y portadas, sin CLS en las fichas, caché de respuestas GET en el cliente.

### 13. Exportar clasificación
Botón de descarga CSV/imagen de la tabla de posiciones.

### 14. Checklist manual de CRUD contra MySQL
Registrar en `docs/05-calidad/TEST-PLAN.md` la evidencia que falta para W5.

### 15. Móvil Expo mínimo (si sobra tiempo)
Login + listado de partidos y noticias en Expo Go contra la API local.

---

## Reglas de ejecución (iguales a las anteriores)

1. **API-first:** cada feature que toque datos se cierra primero en la API (endpoint + servicio + test) y después se conecta a la Web. Blazor no toca MySQL ni replica reglas.
2. **Un ítem por vez**, con su criterio de "terminado" repetido antes de empezar.
3. **Verificación antes de cada push:** `dotnet build Reporteros.sln` (0 errores) → `dotnet test Reporteros.sln` (verde) → `dotnet format Reporteros.sln --verify-no-changes` (sin errores).
4. **Commits en español**, conventional, un tipo de cambio por commit. Actualizar `CHANGELOG.md`. Push solo cuando el equipo lo diga.
5. **No commitear:** `appsettings.Development.json`, `bin/`, `obj/`, `assets/NEW/`, connection strings, `Jwt:Key`, `*.pem`, `.env`.
6. **Sin SQL crudo:** `grep -rn "FromSqlRaw\|ExecuteSqlRaw\|ExecuteSql(" src/` debe seguir vacío.
7. **Prioridad real:** la demo (ver `PLAN` anterior §7, ítem 1) manda sobre cualquier feature de esta lista. Si compiten, se va primero lo que se evalúa.
8. Si un ítem no se puede hacer: se marca "no hecho + motivo" y se sigue con el siguiente.

---

## Orden sugerido de tandas

| Tanda | Valor | Riesgo si se salta |
|---|---|---|
| 1 | Seguridad (1, 2) + lo más visible en demo (3, 4, 5) | alto |
| 2 | Robustez y pulido (6–10) | medio |
| 3 | Adornos y cierre (11–15) | bajo — **es la línea de corte** |
