export interface UsuarioRegistroDTO {
  nombre: string;
  email: string;
  password: string;
  confirmPassword: string;
}

export interface LoginRequestDTO {
  email: string;
  password: string;
}

export interface LoginResponseDTO {
  token: string;
  usuario: UsuarioInfoDTO;
}

export interface UsuarioInfoDTO {
  id: number;
  nombre: string;
  email: string;
  rol: string;
  activo: boolean;
}

export interface ArticuloReadDTO {
  id: number;
  titulo: string;
  slug: string;
  resumen: string;
  contenido: string;
  portadaUrl: string | null;
  fechaPublicacion: string | null;
  autorNombre: string;
  autorId: number;
}

export interface TemporadaReadDTO {
  id: number;
  competicionId: number;
  competicionNombre: string;
  etiqueta: string;
  inicio: string;
  fin: string;
  estado: string;
}
export interface CompeticionReadDTO { id: number; deporteId: number; deporteNombre: string; nombre: string; ambito: string; formato: string; urlLogo?: string | null; }

export interface PartidoReadDTO {
  id: number;
  temporadaId: number;
  competicionNombre: string;
  deporteNombre: string;
  equipoLocalNombre: string;
  equipoVisitanteNombre: string;
  programadoEn: string;
  estado: string;
  puntosLocal: number | null;
  puntosVisitante: number | null;
  fuenteTitulo?: string | null;
  publicadoEn?: string | null;
  actualizadoEn?: string;
  version?: number;
}

export interface StandingsReadDTO {
  equipoId: number;
  equipoNombre: string;
  pj: number;
  pg: number;
  pe: number;
  pp: number;
  gf: number;
  gc: number;
  dg: number;
  pts: number;
}

export interface AuthState {
  token: string | null;
  usuario: UsuarioInfoDTO | null;
  isAuthenticated: boolean;
  isLoading: boolean;
}

export type RootStackParamList = {
  Login: undefined;
  Registro: undefined;
  Home: undefined;
  ArticuloDetalle: { slug: string };
  PartidoDetalle: { partidoId: number };
  TorneoDetalle: { competicionId: number };
  Noticias: undefined;
  Perfil: undefined;
  Error: { mensaje?: string; titulo?: string; onReintentar?: () => void };
  NotFound: undefined;
  // Pantallas internas del stack (envueltas en navegadores anidados)
  Auth: undefined;
  Main: undefined;
};

export type BottomTabParamList = {
  Home: undefined;
  Perfil: undefined;
};
