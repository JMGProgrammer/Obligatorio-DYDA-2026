import { api } from '../api';
import { ArticuloReadDTO } from '../types';

export const articuloService = {
  /**
   * Lista los artículos publicados (público).
   */
  async listarPublicados(): Promise<ArticuloReadDTO[]> {
    const { data } = await api.get<ArticuloReadDTO[]>('/api/v1/articulos');
    return data;
  },

  /**
   * Obtiene el detalle de un artículo por su slug (público).
   */
  async obtenerPorSlug(slug: string): Promise<ArticuloReadDTO> {
    const { data } = await api.get<ArticuloReadDTO>(
      `/api/v1/articulos/${slug}`
    );
    return data;
  },
};
