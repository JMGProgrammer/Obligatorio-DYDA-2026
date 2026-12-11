import { api, guardarToken, eliminarToken, obtenerToken } from '../api';
import {
  LoginRequestDTO,
  LoginResponseDTO,
  UsuarioRegistroDTO,
  UsuarioInfoDTO,
} from '../types';

export const authService = {
  /**
   * Autentica al usuario y guarda el token.
   */
  async login(dto: LoginRequestDTO): Promise<LoginResponseDTO> {
    const { data } = await api.post<LoginResponseDTO>(
      '/api/v1/auth/login',
      { correo: dto.email, password: dto.password }
    );
    if (data.token) {
      await guardarToken(data.token);
    }
    return data;
  },

  /**
   * Registra un nuevo usuario.
   */
  async registro(dto: UsuarioRegistroDTO): Promise<UsuarioInfoDTO> {
    const { data } = await api.post<UsuarioInfoDTO>(
      '/api/v1/auth/registro',
      { correo: dto.email, nombreMostrado: dto.nombre, password: dto.password }
    );
    return data;
  },

  /**
   * Obtiene el perfil del usuario autenticado.
   */
  async me(): Promise<UsuarioInfoDTO> {
    const { data } = await api.get<UsuarioInfoDTO>('/api/v1/auth/me');
    return data;
  },

  /**
   * Cierra sesión eliminando el token.
   */
  async logout(): Promise<void> {
    await eliminarToken();
  },

  /**
   * Verifica si hay un token almacenado (sin validar con el servidor).
   */
  async tieneToken(): Promise<boolean> {
    const token = await obtenerToken();
    return !!token;
  },
};
