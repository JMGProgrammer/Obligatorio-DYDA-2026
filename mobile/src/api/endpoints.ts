import { Platform } from 'react-native';

declare const process: { env?: { EXPO_PUBLIC_API_URL?: string } };

// En un celular físico definir EXPO_PUBLIC_API_URL con la IP LAN de la PC.
// 0.0.0.0 es una dirección de escucha del servidor, no un destino del cliente.
export const API_BASE_URL = process.env?.EXPO_PUBLIC_API_URL ||
  (Platform.OS === 'android' ? 'http://10.0.2.2:5279' : 'http://localhost:5279');

export const ENDPOINTS = {
  auth: {
    login: '/api/v1/auth/login',
    registro: '/api/v1/auth/registro',
    me: '/api/v1/auth/me',
  },
  articulos: {
    listar: '/api/v1/articulos',
    detalle: (slug: string) => `/api/v1/articulos/${slug}`,
  },
  competiciones: {
    listar: '/api/v1/competiciones',
  },
  temporadas: {
    listar: '/api/v1/temporadas',
    clasificacion: (temporadaId: number) => `/api/v1/temporadas/${temporadaId}/clasificacion`,
  },
  partidos: {
    porTemporada: (temporadaId: number) => `/api/v1/partidos/por-temporada/${temporadaId}`,
    detalle: (id: number) => `/api/v1/partidos/${id}`,
  },
} as const;
