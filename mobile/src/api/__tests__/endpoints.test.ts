import { ENDPOINTS } from '../endpoints';

describe('ENDPOINTS', () => {
  it('auth debe tener login, registro y me', () => {
    expect(ENDPOINTS.auth.login).toBe('/api/v1/auth/login');
    expect(ENDPOINTS.auth.registro).toBe('/api/v1/auth/registro');
    expect(ENDPOINTS.auth.me).toBe('/api/v1/auth/me');
  });

  it('articulos debe tener listar y detalle', () => {
    expect(ENDPOINTS.articulos.listar).toBe('/api/v1/articulos');
    expect(ENDPOINTS.articulos.detalle('mi-slug')).toBe('/api/v1/articulos/mi-slug');
  });

  it('competiciones debe tener listar', () => {
    expect(ENDPOINTS.competiciones.listar).toBe('/api/v1/competiciones');
  });

  it('temporadas debe tener listar y clasificacion', () => {
    expect(ENDPOINTS.temporadas.listar).toBe('/api/v1/temporadas');
    expect(ENDPOINTS.temporadas.clasificacion(1)).toBe('/api/v1/temporadas/1/clasificacion');
  });

  it('partidos debe tener porTemporada y detalle', () => {
    expect(ENDPOINTS.partidos.porTemporada(1)).toBe('/api/v1/partidos/por-temporada/1');
    expect(ENDPOINTS.partidos.detalle(42)).toBe('/api/v1/partidos/42');
  });
});
