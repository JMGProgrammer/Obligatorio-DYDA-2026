import { api } from '../api';
import { API_BASE_URL, ENDPOINTS } from '../api/endpoints';
import {
  guardarCompeticiones,
  obtenerCompeticionesCache,
  guardarPartidosCache,
  obtenerPartidosCache,
} from './cacheService';
import { CompeticionReadDTO, PartidoReadDTO, StandingsReadDTO, TemporadaReadDTO } from '../types';

export const deportesService = {
  async listarCompeticiones(): Promise<CompeticionReadDTO[]> {
    try {
      const { data } = await api.get<CompeticionReadDTO[]>(ENDPOINTS.competiciones.listar);
      await guardarCompeticiones(data);
      return data;
    } catch {
      const cached = await obtenerCompeticionesCache();
      if (cached) return cached as CompeticionReadDTO[];
      throw new Error('Sin conexión y sin caché de competiciones.');
    }
  },
  async listarTemporadas(): Promise<TemporadaReadDTO[]> {
    const { data } = await api.get<TemporadaReadDTO[]>(ENDPOINTS.temporadas.listar);
    return data;
  },
  async listarPartidos(temporadaId: number): Promise<PartidoReadDTO[]> {
    try {
      const { data } = await api.get<PartidoReadDTO[]>(ENDPOINTS.partidos.porTemporada(temporadaId));
      await guardarPartidosCache(temporadaId, data);
      return data;
    } catch {
      const cached = await obtenerPartidosCache(temporadaId);
      if (cached) return cached as PartidoReadDTO[];
      throw new Error('Sin conexión y sin caché de partidos.');
    }
  },
  async listarTabla(temporadaId: number): Promise<StandingsReadDTO[]> {
    const { data } = await api.get<StandingsReadDTO[]>(ENDPOINTS.temporadas.clasificacion(temporadaId));
    return data;
  },
  async obtenerPartido(id: number): Promise<PartidoReadDTO> {
    const { data } = await api.get<PartidoReadDTO>(ENDPOINTS.partidos.detalle(id));
    return data;
  },
};

export { API_BASE_URL };
