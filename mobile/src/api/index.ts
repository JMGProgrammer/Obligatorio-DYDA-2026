import { default as axios, AxiosError, InternalAxiosRequestConfig } from 'axios';
import * as SecureStore from 'expo-secure-store';
import { API_BASE_URL } from './endpoints';
import { Alert } from 'react-native';

const TOKEN_KEY = 'reporteros_token';

export const api = axios.create({
  baseURL: API_BASE_URL,
  timeout: 15000, // 15 segundos
  headers: {
    'Content-Type': 'application/json',
    Accept: 'application/json',
  },
});

/**
 * Guarda el token JWT de forma segura en el dispositivo.
 */
export async function guardarToken(token: string): Promise<void> {
  await SecureStore.setItemAsync(TOKEN_KEY, token);
}

/**
 * Recupera el token JWT almacenado.
 */
export async function obtenerToken(): Promise<string | null> {
  return (await SecureStore.getItemAsync(TOKEN_KEY)) ?? null;
}

/**
 * Elimina el token JWT almacenado (logout).
 */
export async function eliminarToken(): Promise<void> {
  await SecureStore.deleteItemAsync(TOKEN_KEY);
}

/**
 * Interceptor de request: inyecta el Bearer token en cada llamada.
 */
api.interceptors.request.use(
  async (config: InternalAxiosRequestConfig) => {
    const token = await obtenerToken();
    if (token && config.headers) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error: AxiosError) => Promise.reject(error)
);

/**
 * Interceptor de response: si el token expiró (401), lo elimina y puede disparar logout.
 * Si hay conflicto de versión (409), notifica al consumidor para que ofrezca reintentar.
 */
let logoutCallback: (() => void) | null = null;
let conflictoCallback: (() => void) | null = null;

export const onTokenExpirado = (callback: () => void) => {
  logoutCallback = callback;
};

export const onConflictoVersion = (callback: () => void) => {
  conflictoCallback = callback;
};

api.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    if (error.response?.status === 401) {
      await eliminarToken();
      if (logoutCallback) {
        logoutCallback();
      }
      return Promise.reject(error);
    }

    if (error.response?.status === 409) {
      Alert.alert(
        'Conflicto de versión',
        'El registro fue modificado por otro usuario. Refrescá la pantalla y volvé a intentar.',
        [
          { text: 'OK', style: 'cancel' },
        ]
      );
      if (conflictoCallback) {
        conflictoCallback();
      }
      return Promise.reject(error);
    }

    return Promise.reject(error);
  }
);

export { TOKEN_KEY };
