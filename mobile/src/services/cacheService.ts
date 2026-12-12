import AsyncStorage from '@react-native-async-storage/async-storage';

const CACHE_COMPETICIONES = 'cache_competiciones';
const CACHE_PARTIDOS = 'cache_partidos_';
const CACHE_TTL = 5 * 60 * 1000; // 5 minutos de vigencia

interface CacheEntry<T> {
  data: T;
  timestamp: number;
}

/**
 * Guarda una lista de competiciones en caché local.
 */
export async function guardarCompeticiones(data: unknown): Promise<void> {
  try {
    const entry: CacheEntry<unknown> = { data, timestamp: Date.now() };
    await AsyncStorage.setItem(CACHE_COMPETICIONES, JSON.stringify(entry));
  } catch {
    // Silencioso: el caché es opcional
  }
}

/**
 * Obtiene las competiciones en caché si no expiraron.
 */
export async function obtenerCompeticionesCache(): Promise<unknown | null> {
  try {
    const raw = await AsyncStorage.getItem(CACHE_COMPETICIONES);
    if (!raw) return null;
    const entry: CacheEntry<unknown> = JSON.parse(raw);
    if (Date.now() - entry.timestamp > CACHE_TTL) return null;
    return entry.data;
  } catch {
    return null;
  }
}

/**
 * Guarda los partidos de una temporada en caché local.
 */
export async function guardarPartidosCache(temporadaId: number, data: unknown): Promise<void> {
  try {
    const entry: CacheEntry<unknown> = { data, timestamp: Date.now() };
    await AsyncStorage.setItem(`${CACHE_PARTIDOS}${temporadaId}`, JSON.stringify(entry));
  } catch {
    // Silencioso
  }
}

/**
 * Obtiene los partidos de una temporada desde caché si no expiraron.
 */
export async function obtenerPartidosCache(temporadaId: number): Promise<unknown | null> {
  try {
    const raw = await AsyncStorage.getItem(`${CACHE_PARTIDOS}${temporadaId}`);
    if (!raw) return null;
    const entry: CacheEntry<unknown> = JSON.parse(raw);
    if (Date.now() - entry.timestamp > CACHE_TTL) return null;
    return entry.data;
  } catch {
    return null;
  }
}

/**
 * Limpia todo el caché.
 */
export async function limpiarCache(): Promise<void> {
  try {
    const keys = await AsyncStorage.getAllKeys();
    const cacheKeys = keys.filter((k) => k.startsWith(CACHE_COMPETICIONES) || k.startsWith(CACHE_PARTIDOS));
    await Promise.all(cacheKeys.map((k) => AsyncStorage.removeItem(k)));
  } catch {
    // Silencioso
  }
}
