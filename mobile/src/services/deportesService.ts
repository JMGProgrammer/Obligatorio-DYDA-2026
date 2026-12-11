import { api } from '../api';
import { CompeticionReadDTO, PartidoReadDTO, StandingsReadDTO, TemporadaReadDTO } from '../types';

export const deportesService = {
  async listarCompeticiones(): Promise<CompeticionReadDTO[]> { const { data } = await api.get<CompeticionReadDTO[]>('/api/v1/competiciones'); return data; },
  async listarTemporadas(): Promise<TemporadaReadDTO[]> {
    const { data } = await api.get<TemporadaReadDTO[]>('/api/v1/temporadas');
    return data;
  },

  async listarPartidos(temporadaId: number): Promise<PartidoReadDTO[]> {
    const { data } = await api.get<PartidoReadDTO[]>(
      `/api/v1/partidos/por-temporada/${temporadaId}`
    );
    return data;
  },

  async listarTabla(temporadaId: number): Promise<StandingsReadDTO[]> {
    const { data } = await api.get<StandingsReadDTO[]>(`/api/v1/temporadas/${temporadaId}/clasificacion`);
    return data;
  },

  async obtenerPartido(id: number): Promise<PartidoReadDTO> {
    const { data } = await api.get<PartidoReadDTO>(`/api/v1/partidos/${id}`);
    return data;
  },
};
