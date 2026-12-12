# DEPLOYMENT | Entornos, configuración y ejecución

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> **Stack confirmado por el equipo:** ASP.NET Core Web API (C#) · MySQL · Blazor Web App (.NET) · Expo + React Native (Expo Go) vía HTTP/JSON.
> Estado: especificación de trabajo; validar exigencias específicas con la docencia.

## Entornos
- **Local:** MySQL local o contenedor, API en puerto de desarrollo, Blazor en otro puerto. URLs separadas y documentadas.
- **Testing:** base de pruebas aislada y migraciones automáticas solo cuando corresponda; datos ficticios.
- **Demo:** API y Blazor accesibles por HTTPS, MySQL privada; URLs conocidas por docentes.

## Configuración recomendada
API: `ConnectionStrings:DefaultConnection`, `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`, `AllowedHosts` y logs, todos como secretos/variables de entorno. Blazor: `Api:BaseUrl` accesible desde el servidor web. **No** incrustar credenciales MySQL ni tokens en componentes `.razor` o archivos estáticos. Plantilla sin secretos: `src/Reporteros.Api/appsettings.Development.json.example`.

## Arranque reproducible
1. Restaurar paquetes desde `dotnet restore`.
2. Iniciar MySQL y crear credencial de servicio sin privilegios de root.
3. Aplicar migraciones EF (si se adopta ORM) o scripts versionados aprobados.
4. Arrancar `Reporteros.Api`, verificar `/health` y `GET /api/v1/deportes`.
5. Arrancar `Reporteros.Web` con `Api:BaseUrl` correcto.
6. Probar consulta desde Blazor, curl/Postman y registro admin.

## Orígenes y CORS
La necesidad y el origen CORS dependen de si la llamada HTTP se ejecuta desde servidor Blazor o navegador. Configurar solo orígenes realmente necesarios; evitar habilitar `AllowAnyOrigin` con credenciales.

## Observabilidad
Logs por componente y correlation id; sin contraseñas ni tokens. Registrar cambios sensibles y errores de base de datos. Health checks, rate limiting y logging estructurado son mejoras recomendadas si las exige el curso.

## Backups
Guardar backups fuera del mismo volumen principal, probar restauración, preservar migraciones y procedimiento para recrear datos demo. No subir dumps con cuentas reales.

## Despliegue (documentación, contexto académico)

La API y el cliente móvil no se despliegan en producción para esta entrega académica. Se documenta cómo se haría si fuera necesario:

**API (ASP.NET Core):**
- Publicar con `dotnet publish src/Reporteros.Api -c Release -o ./publish`.
- Ejecutar `./publish/Reporteros.Api` con variables de entorno `ConnectionStrings:DefaultConnection`, `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`, `AllowedHosts` y `ASPNETCORE_ENVIRONMENT=Production`.
- `Jwt:Key` es obligatoria fuera de Development; la API falla en arranque si falta.
- La cadena de conexión y los secretos se inyectan como variables de entorno o secretos del entorno de ejecución; nunca se commitean.

**Cliente móvil (Expo / React Native):**
- El cliente se distribuye vía Expo Go para desarrollo o con `eas build` para generación de binarios nativos (iOS/Android).
- Definir `EXPO_PUBLIC_API_URL` con la URL de la API accesible desde la red donde corra el cliente (en celular físico, la IP LAN del servidor, no `localhost`).
- El cliente consume exclusivamente la API por HTTP/JSON; nunca accede a MySQL directamente.

**No se despliega nada automáticamente en este repositorio.** El CI (`.github/workflows/ci.yml`) solo ejecuta build, formato, pruebas backend y pruebas móviles; no realiza despliegue a ningún entorno.

## Entrega
Repositorio con solución, docs, scripts/migraciones, README de instalación, archivo de configuración de ejemplo **sin secretos**, colección HTTP/OpenAPI y demo reproducible.
