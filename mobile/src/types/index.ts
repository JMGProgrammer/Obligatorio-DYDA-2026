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
  Perfil: undefined;
  // Pantallas internas del stack (envueltas en navegadores anidados)
  Auth: undefined;
  Main: undefined;
};

export type BottomTabParamList = {
  Home: undefined;
  Perfil: undefined;
};
