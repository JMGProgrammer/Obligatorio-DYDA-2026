import { api, guardarToken, eliminarToken, obtenerToken } from '../api';
import { ENDPOINTS } from '../api/endpoints';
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
      ENDPOINTS.auth.login,
      { correo: dto.email, password: dto.password }
    );
    data.usuario = normalizarUsuario(data.usuario);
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
      ENDPOINTS.auth.registro,
      { correo: dto.email, nombreMostrado: dto.nombre, password: dto.password }
    );
    return normalizarUsuario(data);
  },

  /**
   * Obtiene el perfil del usuario autenticado.
   */
  async me(): Promise<UsuarioInfoDTO> {
    const { data } = await api.get<UsuarioInfoDTO>(ENDPOINTS.auth.me);
    return normalizarUsuario(data);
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

function normalizarUsuario(usuario: any): UsuarioInfoDTO {
  return { id: usuario.id, nombre: usuario.nombre ?? usuario.nombreMostrado ?? '', email: usuario.email ?? usuario.correo ?? '', rol: usuario.rol ?? '', activo: usuario.activo ?? true };
}
