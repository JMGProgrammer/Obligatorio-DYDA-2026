# REPORTEROS — Móvil

> **REPORTEROS — Centro de información deportiva uruguaya**  
> Equipo: Juan Meny · Mateo Rilla · Facundo Villalba  
> Cliente móvil Expo + React Native que consume la API ASP.NET Core por HTTP/JSON.

## Alcance

Solo lectura para el público general:
- Login y registro de usuarios.
- Home con próximos encuentros y crónicas recientes.
- Listado de competiciones, temporadas y partidos por temporada.
- Detalle de partido y detalle de noticia (crónica).
- Clasificación (tabla de posiciones) por temporada.
- Perfil de usuario.

El cliente **nunca consulta MySQL directamente**; toda la lógica de negocio y autorización reside en la API.

## Requisitos previos

1. Tener Node.js instalado (v20 o superior recomendado).
2. Tener la API de REPORTEROS corriendo y accesible desde la red donde se ejecutará el móvil.
3. Tener Expo Go instalado en el dispositivo físico o emulador.

## Instalación

```bash
cd mobile
npm install
```

## Configuración

Copiar `mobile/.env.example` a `mobile/.env` y definir `EXPO_PUBLIC_API_URL`:

```
EXPO_PUBLIC_API_URL=http://<IP_LAN_DEL_SERVIDOR>:5279
```

- En **emulador Android**: usar `http://10.0.2.2:5279`.
- En **celular físico**: usar la IP LAN de la PC donde corre la API (ej. `http://192.168.1.42:5279`), no `localhost`.

## Ejecución

```bash
cd mobile
npx expo start
```

Escanea el código QR con Expo Go (Android o iOS) para abrir la app.

## Scripts disponibles

| Script | Descripción |
|--------|-------------|
| `npm start` | Inicia el servidor de desarrollo de Expo |
| `npx tsc --noEmit` | Verificación de tipos TypeScript |
| `npx expo lint` | Lint del proyecto móvil |
| `npm test` | Pruebas unitarias (Jest) |

## Calidad

- `tsc --noEmit`: sin errores de tipos.
- `expo lint`: sin errores críticos.
- `npm test`: 11 pruebas pasando (`authService` y `endpoints`).

## Estructura

```
mobile/
  src/
    api/          Endpoints centralizados y cliente axios con interceptores (Bearer, 401, 409)
    services/     Servicios de dominio (auth, deportes, artículos, caché)
    context/      AuthContext (gestión de sesión y expiración JWT)
    screens/      Pantallas (Login, Registro, Home, Noticias, Partidos, Torneos, Perfil)
    components/   Componentes reutilizables (tarjetas, tablas)
    types/        Tipos TypeScript compartidos con la API
    navigation/   Navegación React Navigation (native-stack + bottom-tabs)
  .env.example    Plantilla de variables de entorno sin secretos
  babel.config.js Configuración de Babel para Expo
  jest.config.js  Configuración de Jest para pruebas móviles
```

## Notas de seguridad

- El token JWT se almacena de forma segura con `expo-secure-store`.
- La API valida el JWT en cada petición protegida (`[Authorize]`).
- El interceptor de axios inyecta automáticamente el header `Bearer` y maneja `401` (expiración) y `409` (conflicto de versión).
- Nunca commitear `mobile/.env` ni credenciales reales.
