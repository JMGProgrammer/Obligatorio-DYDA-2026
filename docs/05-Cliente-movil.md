# 5. Cliente móvil (Expo + React Native)

## 5.1 Vista general

- Carpeta: `mobile/` (no forma parte de `Reporteros.sln`; comparte exclusivamente el contrato HTTP/JSON).
- Stack: Expo SDK 58, React Native 0.88.2, React 19.3.0, TypeScript estricto.
- Validado en desarrollo con Expo Go.
- Alcance declarado: solo lectura (consulta pública y autenticación).

## 5.2 Estructura de directorios

```
mobile/
├── App.tsx                  # Punto de entrada: SafeAreaProvider + AuthProvider + AppNavigator
├── app.json                 # Configuración Expo (nombre, slug, versión, íconos, plugins)
├── package.json             # Dependencias y scripts
├── tsconfig.json            # TypeScript estricto
├── .gitignore               # node_modules, .expo, ios/, android/, etc.
├── assets/                  # Íconos, splash, imágenes estáticas
├── src/
│   ├── api/
│   │   ├── endpoints.ts     # Base URL y rutas de endpoints
│   │   └── index.ts         # Instancia axios, interceptores, SecureStore
│   ├── components/
│   │   └── ArticuloCard.tsx # Tarjeta de noticia reutilizable
│   ├── constants/
│   │   └── sportsAssets.ts  # Logos de campeonatos y escudos de equipos
│   ├── context/
│   │   └── AuthContext.tsx  # Proveedor de autenticación
│   ├── navigation/
│   │   └── AppNavigator.tsx # Stack + Bottom Tabs
│   ├── screens/
│   │   ├── HomeScreen.tsx
│   │   ├── LoginScreen.tsx
│   │   ├── RegistroScreen.tsx
│   │   ├── NoticiasScreen.tsx
│   │   ├── ArticuloDetalleScreen.tsx
│   │   ├── PartidoDetalleScreen.tsx
│   │   ├── TorneosScreen.tsx
│   │   ├── TorneoDetalleScreen.tsx
│   │   └── PerfilScreen.tsx
│   ├── services/
│   │   ├── authService.ts
│   │   ├── deportesService.ts
│   │   └── articuloService.ts
│   └── types/
│       └── index.ts         # DTOs y tipos TypeScript
```

## 5.3 Capa de red (`src/api/`)

- `API_BASE_URL`: usa `EXPO_PUBLIC_API_URL` o, por defecto, `http://10.0.2.2:5279` en Android emulador y `http://localhost:5279` en iOS.
- `ENDPOINTS.auth`: `login`, `registro`, `me`.
- `ENDPOINTS.articulos`: `listar`, `detalle(slug)`.
- Interceptor de request: inyecta `Authorization: Bearer <token>` desde `expo-secure-store`.
- Interceptor de response: ante `401`, elimina el token y dispara logout.
- Timeout 15 s, headers JSON.

> En celular físico definir `EXPO_PUBLIC_API_URL` con la IP LAN de la PC. `0.0.0.0` es dirección de escucha del servidor, no destino del cliente.

## 5.4 Autenticación

**Servicios (`authService.ts`):**
- `login(dto)`: `POST /api/v1/auth/login`, guarda token, normaliza usuario.
- `registro(dto)`: `POST /api/v1/auth/registro`, alta como visitante.
- `me()`: `GET /api/v1/auth/me`, perfil del usuario autenticado.
- `logout()`: elimina token.
- `tieneToken()`: verifica presencia de token sin llamar al servidor.

**Contexto (`AuthContext.tsx`):**
- `AuthProvider` expone: `state`, `login`, `registro`, `logout`, `checkAuth`.
- `checkAuth()` se ejecuta en `useEffect` al montar: si hay token, consulta `/api/v1/auth/me`.
- Pantallas públicas (Login, Registro) vs privadas (pestañas Home, Noticias, Torneos, Perfil) según `isAuthenticated`.

## 5.5 Servicios de dominio

- `deportesService.ts`: competiciones, temporadas, partidos por temporada, clasificación, detalle de partido.
- `articuloService.ts`: listar publicados, detalle por slug.

## 5.6 Navegación

- `@react-navigation/native-stack` + `@react-navigation/bottom-tabs`.
- Stack público: Login, Registro.
- Pestañas privadas: Home, Noticias, Torneos, Perfil.
- Detalles apilados: ArticuloDetalle, PartidoDetalle, TorneoDetalle.

## 5.7 Pantallas móviles

| Pantalla | Propósito | Datos de la API |
| :---- | :---- | :---- |
| Login | Autenticación JWT | `/api/v1/auth/login` |
| Registro | Alta de cuenta como visitante | `/api/v1/auth/registro` |
| Home | Últimos resultados, próximos encuentros, accesos por disciplina | Pública |
| Noticias | Listado de artículos publicados | `GET /api/v1/articulos` |
| Detalle de noticia | Cuerpo, autor, fecha, fuente | `GET /api/v1/articulos/{slug}` |
| Torneos | Catálogo de ligas por deporte | `GET /api/v1/competiciones` |
| Detalle de torneo | Ficha de competición y temporadas | `competiciones/{id}` |
| Detalle de partido | Estado, marcador, fuente, actualización | `GET /api/v1/partidos/{id}` |
| Perfil | Usuario del token autenticado | `GET /api/v1/auth/me` |

## 5.8 Almacenamiento

- `expo-secure-store`: token JWT guardado de forma segura en el dispositivo (clave `reporteros_token`).
- No hay caché offline ni AsyncStorage en esta versión (pendiente).

## 5.9 Comandos y ejecución

Desde `mobile/`:
```bash
npm install
export EXPO_PUBLIC_API_URL="http://<IP-PC>:5279"
npx expo start
npx tsc --noEmit
```

## 5.10 Defectos conocidos (para corregir antes de entregar)

- `package.json` declara `"typescript": "^7.0.2"` (versión inexistente; corregir a `^5.x`).
- No hay script de lint en `package.json` (agregar `lint`).
- `mobile/AGENTS.md` menciona Expo Router pero el código usa React Navigation (unificar).
- No hay manejo de `409` (conflicto de versión) en el interceptor axios.
- No hay pruebas móviles (Jest).
