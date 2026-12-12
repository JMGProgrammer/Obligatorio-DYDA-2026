import { api } from '../api';
import { API_BASE_URL, ENDPOINTS } from '../api/endpoints';
import { CompeticionReadDTO, PartidoReadDTO, StandingsReadDTO, TemporadaReadDTO } from '../types';

export const deportesService = {
  async listarCompeticiones(): Promise<CompeticionReadDTO[]> {
    const { data } = await api.get<CompeticionReadDTO[]>(ENDPOINTS.competiciones.listar);
    return data;
  },
  async listarTemporadas(): Promise<TemporadaReadDTO[]> {
    const { data } = await api.get<TemporadaReadDTO[]>(ENDPOINTS.temporadas.listar);
    return data;
  },
  async listarPartidos(temporadaId: number): Promise<PartidoReadDTO[]> {
    const { data } = await api.get<PartidoReadDTO[]>(ENDPOINTS.partidos.porTemporada(temporadaId));
    return data;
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
