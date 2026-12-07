# LOCAL-SETUP | Puesta en marcha local (guía para el agente del integrante)

> **REPORTEROS · Obligatorio DYDA 2026** · Equipo: Juan Meny, Mateo Rilla, Facundo Villalba
> **Audiencia:** el agente de IA (o el integrante) que clonó el repo y necesita dejar API + Web + MySQL funcionando.
> **Objetivo:** que `git pull` → `dotnet ef database update` → `dotnet run` funcione sin improvisar.
> Contrato arquitectónico: Blazor y móvil **no** tocan MySQL; todo pasa por la API (`AGENTS.md`, `docs/04-tecnica/ARCHITECTURE.md`).

---

## 0. Contexto que el agente debe conocer

- Monorepo con `Reporteros.sln`: `src/Reporteros.Api` (ASP.NET Core Web API, EF Core + Pomelo/MySqlConnector) y `src/Reporteros.Web` (Blazor Web App, consumidora HTTP de la API).
- **MySQL local es la única base operativa.** Aiven quedó descartado.
- La cadena de conexión **no está versionada**. Está en user secrets o en `appsettings.Development.json` (ignorado por `.gitignore`: `appsettings.*.json`, salvo `*.example`).
- `appsettings.json` (versionado) **no** contiene connection string ni `Jwt:Key`.
- En Development, `Program.cs` provee un `Jwt:Key` por defecto: **no hace falta configurar JWT en local**.
- Migraciones versionadas (5), aplicadas en orden:
  1. `20261105000907_Inicial`
  2. `20261105003536_SeedDatosPrueba`
  3. `20261105011402_AddPasswordHash`
  4. `20261125141813_SeedDatosPruebaAmpliado`
  5. `20261207222705_AddSimulacionYEquipos2026` (tabla `EstadosSimulacion` + seed de 13 equipos 2026 y 14 inscripciones)
- Los tests usan `EnsureCreated` (crean el esquema desde el modelo actual), por lo que **pasan aunque falte una migración**. Nunca se use `dotnet test` como única prueba de que la DB está al día: usar `dotnet ef migrations list`.

---

## 1. Requisitos

| Requisito | Verificación | Notas |
|---|---|---|
| .NET SDK 10 | `dotnet --version` → 10.x | el rango lo fija `global.json` |
| Git | `git --version` | |
| MySQL 8 o MariaDB local | servicio corriendo, puerto 3306 | |
| dotnet-ef | `dotnet tool restore` | se instala desde `.config/dotnet-tools.json` |

```bash
git pull
dotnet --version
dotnet tool restore
```

**Checkpoint 1:** `git status` limpio y `dotnet tool restore` lista `dotnet-ef`.

---

## 2. Base de datos (MySQL Workbench o cliente SQL)

```sql
CREATE DATABASE reporteros CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

**Checkpoint 2:** el esquema `reporteros` visible en el panel de esquemas.

> No hace falta crear `reporteros_test`: los tests de integración corren sobre **SQLite en memoria** (`DataSource=:memory:`), no contra MySQL.

---

## 3. Cadena de conexión (una sola vez por máquina)

### Opción A — User Secrets (recomendada)

```bash
cd src/Reporteros.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=reporteros;User=root;Password=<PASSWORD_LOCAL>;SslMode=None;"
dotnet user-secrets list
```

### Opción B — archivo local

```bash
cd src/Reporteros.Api
# Windows:  Copy-Item appsettings.Development.json.example appsettings.Development.json
# macOS/Linux: cp appsettings.Development.json.example appsettings.Development.json
```
Editar `Server`, `Port`, `User`, `Password` y `Database`. El archivo ya está ignorado por Git.

**Checkpoint 3:** `dotnet user-secrets list` imprime `ConnectionStrings:DefaultConnection = Server=localhost;...`

### Sobre la contraseña local

- La contraseña de la DB local **la elige cada integrante** y puede ser cualquier cosa: solo tiene que **coincidir con la que tenga su MySQL local** para ese usuario. Es un valor local, no se commitea ni se comparte.
- No hace falta que sea igual a la de los demás integrantes; sí conviene que sea distinta de cualquier contraseña real.
- `Jwt:Key` **no hace falta configurarla en Development** (`Program.cs` tiene un valor por defecto). Si se configura igual, cualquier cadena de 32+ caracteres sirve, ya que firma y validación leen la misma configuración.

**Prohibido:** escribir credenciales en `appsettings.json` (versionado) o en cualquier archivo trackeado. Si quedó una credencial en el historial, rotarla en el proveedor.

---

## 4. Restaurar y compilar

```bash
dotnet restore Reporteros.sln
dotnet build Reporteros.sln
```

**Checkpoint 4:** `Compilación correcta. 0 Advertencia(s) 0 Error(es)`.

---

## 5. Migraciones

```bash
cd src/Reporteros.Api
dotnet ef database update
```

Resultado esperado: `Applying migration '...'` por cada migración pendiente y `Done.`

```bash
dotnet ef migrations list
```

**Checkpoint 5:** las 5 migraciones listadas **sin** `(Pending)`.

### Solución de errores de migración

| Error | Causa | Arreglo |
|---|---|---|
| `Unable to connect to any of the specified MySQL endpoints` / no encuentra la cadena | EF corrió sin entorno Development (user secrets no cargan) | `dotnet ef database update -- --environment Development` |
| `dotnet-ef` no encontrado | falta `dotnet tool restore` | correrlo |
| `Access denied for user 'root'@'localhost'` | password mal copiado | revisar la cadena |
| `Can't connect to MySQL server on 'localhost'` | MySQL apagado o puerto distinto | revisar servicio y `Port` |
| `Table 'reporteros.estados_simulacion' doesn't exist` | la API arrancó sin migrar | volver a la Fase 5 |
| `A migration has already been applied` / historial desalineado | la DB fue creada con `EnsureCreated` | **no** borrar datos a ciegas: avisar al equipo |

> La API **no** migra sola al arrancar (`Database.Migrate()` no está en `Program.cs`): la migración siempre es un paso explícito.

---

## 6. Levantar los servicios (dos terminales)

**Terminal 1 — API**
```bash
dotnet run --project src/Reporteros.Api     # http://localhost:5279
```

**Terminal 2 — Web**
```bash
dotnet run --project src/Reporteros.Web     # http://localhost:5188
```

| Servicio | HTTP | HTTPS |
|---|---|---|
| API | `http://localhost:5279` | `https://localhost:7045` |
| Web | `http://localhost:5188` | `https://localhost:7189` |

### Verificación

```bash
curl http://localhost:5279/health
curl http://localhost:5279/api/v1/deportes
curl http://localhost:5279/openapi/v1.json     # OpenAPI en desarrollo
```

- Navegador → `http://localhost:5188`: portada con escudos, partidos y noticias reales de la DB.
- **No** debe quedarse en "cargando..." indefinidamente ni mostrar placeholders.

**Checkpoint 6:** los tres curls responden 200 y la web pinta datos.

---

## 7. Tests y formato (antes de cualquier push)

```bash
dotnet test Reporteros.sln
dotnet format Reporteros.sln --verify-no-changes
```

**Checkpoint 7:** 20 tests en verde (9 dominio + 11 integración) y `dotnet format` sin errores.

### Nota: los tests no tocan MySQL

`ReporterosWebApplicationFactory` descarta el `DbContext` real y registra uno sobre **SQLite en memoria** (`DataSource=:memory:`), con `EnsureCreatedAsync` para armar el esquema. Por eso:

- **No** se necesita la DB `reporteros_test` ni ningún usuario/password de MySQL para correr `dotnet test`.
- Pasar los tests **no** prueba que la migración esté aplicada en `reporteros`: para eso está `dotnet ef migrations list` (Fase 5).
- `Simulacion:HabilitarBackgroundService` queda en `false` en los tests para que el tick en background no corra durante el arranque.

---

## 8. Errores típicos en runtime

| Sintoma | Causa y arreglo |
|---|---|
| `Falta la configuración 'Jwt:Key' (mínimo 32 caracteres)` | se corrió fuera de Development. Usar `ASPNETCORE_ENVIRONMENT=Development` o definir `Jwt:Key` |
| Login rechaza siempre | misma clave usada para emitir y validar: verificar que API y consumidor lean la misma configuración |
| La web no habla con la API | revisar `Api:BaseUrl` en `src/Reporteros.Web/appsettings.json` → `http://localhost:5279/` |
| `Table 'reporteros.estados_simulacion' doesn't exist` | migración pendiente (Fase 5) |
| Escudos rotos / imágenes 404 | faltan assets en `src/Reporteros.Web/wwwroot/assets/`; pedir al equipo, no commitear a medias |
| Puerto ocupado (`address already in use`) | cerrar la instancia previa o cambiar `applicationUrl` en `Properties/launchSettings.json` (no commitear ese cambio) |
| `dotnet format` falla con `ENDOFLINE` / `CHARSET` | archivo guardado con CRLF o BOM: convertir a `utf-8` sin BOM y fin de línea LF (`.editorconfig`) |

---

## 9. Reglas del repo (no negociables)

1. **Nunca** commitear `appsettings.Development.json`, connection strings, `Jwt:Key`, `*.pem` o `.env`.
2. Commits en **español** con conventional commits (`feat|fix|docs|style|test|chore(alcance): descripción`).
3. **Nunca `git push` sin pedido explícito** del equipo.
4. Actualizar `CHANGELOG.md` (y `VERSION` si aplica) cuando el cambio lo amerite; la historia fina vive en Git.
5. `assets/NEW/` está **ignorado** a propósito (materia prima en crudo). Los assets versionados van en `assets/` y su espejo en `src/Reporteros.Web/wwwroot/assets/`.
6. No editar tablas manualmente en la DB: los cambios de esquema van por migraciones EF (`dotnet ef migrations add <Nombre>`).
7. No replicar reglas de negocio en Blazor: la API es el contrato.
8. Orden de verificación barato → caro: `dotnet build` → `dotnet test` → `dotnet format --verify-no-changes`.

---

## 10. Secuencia mínima de arranque (copy-paste)

```bash
git pull
dotnet tool restore
dotnet restore Reporteros.sln
dotnet build Reporteros.sln
cd src/Reporteros.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=reporteros;User=root;Password=<PASSWORD_LOCAL>;SslMode=None;"
dotnet ef database update
dotnet ef migrations list        # sin (Pending)
dotnet run                       # terminal 1 → http://localhost:5279
# otra terminal:
dotnet run --project src/Reporteros.Web   # terminal 2 → http://localhost:5188
curl http://localhost:5279/health
```

---

## 11. Si algo se rompe y no se puede arreglar localmente

1. **No** hacer `git push`, **no** borrar la DB, **no** editar migraciones existentes.
2. Capturar: comando exacto + salida completa + `git status` + `git log --oneline -5`.
3. `git stash` (si hay cambios propios) y probar con `git pull` limpio para descartar el estado local.
4. Avisar al equipo con ese contexto antes de cualquier cambio estructural.

**Referencias:** `AGENTS.md` · `README.md` (Desarrollo local) · `docs/04-tecnica/DATABASE.md` · `docs/04-tecnica/ARCHITECTURE.md` · `docs/06-gestion/TEAM-WORKFLOW.md`
