This is an Expo/React Native mobile application. Prioritize mobile-first patterns, performance, and cross-platform compatibility.

## Expo has changed — do not trust your training data

Expo ships breaking changes every SDK release. APIs you remember are likely renamed, moved, or removed. Before writing any code that touches an Expo, EAS, or React Native API:

1. Read the major version of the `expo` package in `package.json`.
2. Fetch the matching versioned docs: `https://docs.expo.dev/versions/v<major>.0.0/`
3. For anything else, fetch https://docs.expo.dev/llms.txt — an index of all Expo docs with corrections to common LLM misconceptions. Follow its links to the specific page you need; never answer from memory.

## Commands

Use `bunx` instead of `npx` if the project uses bun (`bun.lock` present).

```bash
npx expo install <package>  # ALWAYS use instead of npm/yarn/pnpm/bun add — resolves SDK-compatible versions
npx expo start              # start the dev server
npx expo lint               # lint
npx tsc --noEmit            # typecheck
npx expo-doctor             # diagnose dependency and config issues
npx expo install --fix      # fix incompatible package versions
```

Run lint and typecheck before declaring any task done.

## Navigation & Routing

- Use **React Navigation** (`@react-navigation/native-stack` + `@react-navigation/bottom-tabs`). Las rutas y navegadores viven en `src/navigation/` y las pantallas en `src/screens/`. No usar Expo Router (`src/app/`).
- Importa `NavigationContainer`, `createNativeStackNavigator` y `createBottomTabNavigator` desde `@react-navigation/*`.
- Usa `useNavigation` y `useRoute` para navegar entre pantallas y pasar parámetros tipados.
- Los tipos de navegación se definen en `mobile/src/types/index.ts` (`RootStackParamList`).
- Docs: https://reactnavigation.org/docs/getting-started

## Building with EAS

Use EAS to build, sign, and submit the app in the cloud (`eas build`, `eas submit`) and to ship over-the-air updates (`eas update`) — no local Xcode or Android Studio required. Run EAS CLI as `bunx eas-cli <command>` in Bun projects, or `npx eas-cli@latest <command>` otherwise; substitute that for bare `eas` in docs examples.
Docs: https://docs.expo.dev/eas/index.md

## Rules

- If `ios/` and `android/` directories do not exist, they are generated (Continuous Native Generation). Never create or edit them by hand — configure native behavior in `app.json` and config plugins.
- Expo Go only includes its bundled native modules. After adding a library with native code, the app needs a development build: `npx expo run:ios|android` locally, or `eas build --profile development`.
- Prefer recommended Expo modules over third-party libraries, and check your available skills before adding dependencies. Docs: https://docs.expo.dev/versions/latest/index.md

## Alcance de autenticación (v1.0)

- No se implementa **Refresh Token** en v1.0. La API de REPORTEROS no expone endpoint de refresh y el JWT tiene expiración de 8 horas.
- Cuando el token expira, la API responde `401`; el interceptor de `mobile/src/api/index.ts` elimina el token almacenado y dispara el logout. El usuario debe volver a hacer login.
- La validación local de expiración (`tokenEstaExpirado` en `AuthContext`) evita llamar a `/api/v1/auth/me` con un token claramente vencido, pero no renueva la sesión.
- Si en el futuro se requiere sesión larga, se debe agregar un endpoint `POST /api/v1/auth/refresh` en la API y su consumo en el móvil.
