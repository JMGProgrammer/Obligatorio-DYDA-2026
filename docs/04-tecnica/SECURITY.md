# SECURITY | Seguridad de API, MySQL, Blazor y móvil

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> **Stack confirmado por el equipo:** ASP.NET Core Web API (C#) · MySQL · Blazor Web App (.NET) · Expo + React Native (Expo Go) vía HTTP/JSON.
> Estado: especificación de trabajo; validar exigencias específicas con la docencia.

## Superficie de ataque
Navegador/Blazor, API HTTP, panel de administración, archivos multimedia, conexión MySQL y cliente móvil futuro. El servidor API es la **frontera de confianza**.

## Controles
| Riesgo | Control y prueba |
|---|---|
| SQL injection | ORM/consultas parametrizadas; nunca concatenar SQL desde filtros |
| Escalamiento de privilegios | `[Authorize]`/políticas y prueba a endpoint admin directo |
| IDOR | Validar permisos de operación/lectura según recurso |
| Contraseñas | Identity o hashing resistente con configuración aprobada; jamás texto plano |
| Tokens | Validación servidor, expiración, almacenamiento seguro; no loguearlos |
| CSRF | Antiforgery en endpoints cookie-auth mutables |
| XSS | Codificación de salida Blazor; sanitizar HTML editorial si se admite |
| CORS | Lista explícita de orígenes web, sin wildcard con credenciales |
| Filtración de secretos | User Secrets/variables de entorno, nunca commit ni respuesta API |
| Carga de archivos | Validar MIME real, tamaño, extensión, guardar fuera de raíz ejecutable |
| Datos erróneos | Validación tanto en API como en BD; roles de aprobación |
| DoS y scraping | paginación, límites y rate limiting para endpoints sensibles |
| Auditoría adulterada | permisos estrictos, cambios sensibles dentro de transacción |

## Orígenes permitidos (CORS)

La API registra la política `ReporterosClientes` en `src/Reporteros.Api/Program.cs`
(`AddCors` + `UseCors`) y la aplica antes de la autenticación. Los orígenes
permitidos se configuran en `Cors:OrígenesPermitidos` (`appsettings.json` o
variables de entorno `Cors__OrígenesPermitidos__0`, …):

- Desarrollo: `http://localhost:5188` y `https://localhost:7189` (Blazor), usados por defecto cuando la sección no está configurada.
- Producción: definir explícitamente los orígenes del dominio web y del cliente móvil; con la lista vacía la API no acepta ningún origen (failsafe).
- Nunca se usa `AllowAnyOrigin` combinado con credenciales.

El cliente móvil futuro (Expo) se agregará a esta lista cuando se implemente la FASE 2. El contrato de CORS está cubierto por pruebas automatizadas en `tests/Reporteros.Api.IntegrationTests/CorsContractTests.cs`.

## Rotación de credenciales de base de datos

El entorno operativo actual es **MySQL local** (no hay proveedor Aiven activo).
Históricamente existió un `src/Reporteros.Api/appsettings.Development.json` con
una cadena de conexión que se removió del versionado en el commit `09d96ca`;
ahora solo queda la plantilla sin secretos
`appsettings.Development.json.example`. Ese archivo ya no se trackea y el
historial de Git puede contener referencias antiguas (por ejemplo, mención a
Aiven en commits previos); si se confirma que hubo una credencial real expuesta,
debe rotarse en el correspondiente proveedor/local y, opcionalmente, purgarse
del historial con `git filter-repo` o BFG Repo-Cleaner solo con acuerdo
explícito del equipo.

Acciones de rotación (entorno local MySQL):

1. Rotar la contraseña del usuario de base de datos en MySQL local.
2. Actualizar el secreto local (`dotnet user-secrets`) y las variables de entorno/CI con la nueva contraseña.
3. Verificar que `appsettings.Development.json` no esté tracked (`git ls-files` no debe incluirla) y que no exista connection string ni `Jwt:Key` en archivos commiteados.
4. Rotar también `Jwt:Key` si se sospecha exposición de la clave de firma JWT.

## MySQL
Cuenta de servicio de privilegios mínimos; base separada de pruebas; backup y restore ensayados; acceso remoto solo cuando sea necesario y protegido; nunca publicar puerto 3306 a Internet por comodidad.

## Blazor Interactive Server
La sesión web y el estado de circuito son distintos del estado persistente del dominio. Nunca confiar en estado local para autorizar; seguir políticas API. Verificar comportamiento de reconexión y mensajes cuando API cae.

## Privacidad
Publicar solo datos deportivos pertinentes; consentimientos/fuentes/licencias para fotografías y datos personales. Evitar guardar documentos o perfiles de menores innecesariamente.

## Checklist antes de demo
API y web usan HTTPS según entorno; MySQL no está expuesto; secrets no están en repo; cuentas demo sin contraseñas triviales públicas; permisos probados; errores internos no revelan stack traces; backup disponible.
