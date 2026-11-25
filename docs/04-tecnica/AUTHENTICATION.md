# AUTHENTICATION | Identidad y autorización API + Blazor

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> **Stack confirmado por el equipo:** ASP.NET Core Web API (C#) · MySQL · Blazor Web App (.NET) · Expo + React Native (Expo Go) vía HTTP/JSON.
> Estado: especificación de trabajo; validar exigencias específicas con la docencia.

## Estado
**Implementado:** la API emite JWT Bearer en `POST /api/v1/auth/login` y valida firma, issuer, audience y expiración. La web Blazor conserva la sesión en `sessionStorage` protegido con alcance por pestaña y envía el token por solicitud. La clave de firma se lee de `Jwt:Key` y su ausencia detiene el arranque fuera de desarrollo. Roles en minúsculas: `visitante`, `editor`, `revisor`, `admin`.

## Roles
- `visitante`: acceso público sin login.
- `editor`: crea/edita competiciones, partidos preliminares, borradores de noticias.
- `revisor`: confirma resultados y publicaciones.
- `admin`: administración completa y auditoría.

## Política
- La autorización se verifica en API, **no** por ocultar botones en Blazor.
- La API emite `401` cuando falta autenticación y `403` cuando existe identidad pero falta permiso.
- `Match.PublishResult` requiere Reviewer/Admin; corrección requiere motivo, versión válida y auditoría.
- Evitar permitir a usuarios arbitrarios registrarse como editores; alta de cuentas administrativas controlada.

## Esquema seleccionado
Opción B: bearer tokens emitidos por la API y reutilizables por Blazor y el futuro cliente móvil. No se usa ASP.NET Core Identity; los usuarios demo se siembran con contraseñas hasheadas y la API deriva autor/editor del claim `NameIdentifier`, nunca de datos del formulario.

No enviar contraseñas salvo por HTTPS, no persistir tokens en `localStorage`, no exponer claves en archivos versionados. La API valida firma, issuer, audience y expiración en cada solicitud protegida.

## Flujo ilustrativo
1. Usuario solicita sesión mediante flujo seleccionado.
2. API valida credenciales con proveedor Identity y devuelve el mecanismo acordado.
3. Web conserva un contexto de sesión adecuado a Interactive Server y envía credenciales válidas en operaciones protegidas.
4. API aplica política y rol en cada request; Application también comprueba reglas del recurso.
5. Logout revoca/invalida cuando el esquema lo permite y limpia sesión cliente.

## Pruebas
401 sin login; 403 con rol insuficiente; acceso concedido rol correcto; expiración; logout; CSRF cuando corresponde; intento de modificar rol en payload; pruebas con API directa sin pasar por Blazor.
