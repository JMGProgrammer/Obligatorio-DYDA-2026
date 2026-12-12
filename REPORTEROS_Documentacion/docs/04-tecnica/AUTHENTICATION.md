# AUTHENTICATION | Identidad y autorización API + Blazor

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> **Stack confirmado por el equipo:** ASP.NET Core Web API (C#) · MySQL · Blazor Web App (.NET) · Expo + React Native (Expo Go) vía HTTP/JSON.
> Estado: especificación de trabajo; validar exigencias específicas con la docencia.

## Estado
**Implementado:** la API emite JWT Bearer en `POST /api/v1/auth/login` y valida firma, issuer, audience y expiración. La web Blazor conserva la sesión en `sessionStorage` protegido con alcance por pestaña y envía el token por solicitud. La clave de firma se lee de `Jwt:Key` y su ausencia detiene el arranque fuera de desarrollo. Roles en minúsculas: `visitante`, `editor`, `revisor`, `admin`.

## Roles
- `visitante`: acceso público y cuenta opcional mediante `POST /api/v1/auth/registro`.
- `editor`: programa encuentros, envía marcadores provisionales y mantiene sus borradores.
- `revisor`: confirma o rectifica resultados y decide sobre crónicas ajenas en revisión.
- `admin`: mantiene catálogos, inscripciones y cuentas. También puede resolver revisiones de crónicas ajenas.

## Política
- La autorización se verifica en API, **no** por ocultar botones en Blazor.
- La API emite `401` cuando falta autenticación y `403` cuando existe identidad pero falta permiso.
- `Match.PublishResult` requiere Reviewer/Admin; corrección requiere motivo, versión válida y auditoría.
- El registro asigna `visitante` en el servidor. El administrador cambia roles y desactiva cuentas mediante `/api/v1/admin/usuarios`. El cambio de rol o activación invalida los JWT anteriores sin borrar las relaciones.

## Esquema seleccionado
Opción B: bearer tokens emitidos por la API y reutilizables por Blazor y el futuro cliente móvil. No se usa ASP.NET Core Identity; los usuarios demo se siembran con contraseñas hasheadas y la API deriva autor/editor del claim `NameIdentifier`, nunca de datos del formulario.

Usar HTTPS en despliegue. La API usa `PasswordHasher<Usuario>` y la Web guarda el token en `sessionStorage` protegido. Se valida firma HS256, emisor, audiencia, vigencia, cuenta activa y versión de sesión. Desarrollo genera una clave aleatoria al arrancar cuando `Jwt:Key` está ausente. Fuera de Development, esa clave se configura mediante secreto o variable de entorno. Las sesiones emitidas antes de `v0.1.0` requieren un nuevo inicio de sesión.

## Flujo ilustrativo
1. Usuario solicita sesión mediante flujo seleccionado.
2. API valida credenciales con proveedor Identity y devuelve el mecanismo acordado.
3. Web conserva un contexto de sesión adecuado a Interactive Server y envía credenciales válidas en operaciones protegidas.
4. API aplica política y rol en cada request; Application también comprueba reglas del recurso.
5. El cierre de sesión limpia la pestaña. La revocación por cambio de rol o desactivación se aplica en la API.

Blazor verifica `/api/v1/auth/me` antes de renderizar formularios administrativos. Las llamadas de Blazor se originan en el servidor y Expo nativo usa HTTP directo. La configuración actual no habilita CORS para un frontend de navegador en otro origen.

## Pruebas
401 sin login; 403 con rol insuficiente; acceso concedido rol correcto; expiración; logout; CSRF cuando corresponde; intento de modificar rol en payload; pruebas con API directa sin pasar por Blazor.
