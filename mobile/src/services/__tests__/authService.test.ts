import { authService } from '../authService';
import { api, guardarToken, eliminarToken, obtenerToken } from '../../api';

// Mock del módulo de API para no hacer llamadas reales
jest.mock('../../api', () => ({
  api: {
    post: jest.fn(),
    get: jest.fn(),
  },
  guardarToken: jest.fn(),
  eliminarToken: jest.fn(),
  obtenerToken: jest.fn(),
}));

const mockApiPost = jest.mocked(api).post;
const mockApiGet = jest.mocked(api).get;
const mockGuardarToken = jest.mocked(guardarToken);
const mockEliminarToken = jest.mocked(eliminarToken);
const mockObtenerToken = jest.mocked(obtenerToken);

beforeEach(() => {
  jest.resetAllMocks();
});

describe('authService', () => {
  it('login debe llamar a la API y guardar el token', async () => {
    const dto = { email: 'test@reporteros.uy', password: 'Test12345678!' };
    const token = 'fake-jwt-token';
    mockApiPost.mockResolvedValue({ data: { token, usuario: { id: 1, nombre: 'Test', correo: 'test@reporteros.uy', rol: 'editor', activo: true } } });
    mockObtenerToken.mockResolvedValue(null);

    const resultado = await authService.login(dto);

    expect(mockApiPost).toHaveBeenCalledWith('/api/v1/auth/login', {
      correo: dto.email,
      password: dto.password,
    });
    expect(mockGuardarToken).toHaveBeenCalledWith(token);
    expect(resultado.token).toBe(token);
  });

  it('registro debe llamar a la API', async () => {
    const dto = { email: 'nuevo@reporteros.uy', nombre: 'Nuevo', password: 'Test12345678!', confirmPassword: 'Test12345678!' };
    mockApiPost.mockResolvedValue({ data: { id: 2, nombre: 'Nuevo', correo: 'nuevo@reporteros.uy', rol: 'visitante', activo: true } });

    const resultado = await authService.registro(dto);

    expect(mockApiPost).toHaveBeenCalledWith('/api/v1/auth/registro', {
      correo: dto.email,
      nombreMostrado: dto.nombre,
      password: dto.password,
    });
    expect(resultado.id).toBe(2);
  });

  it('me debe llamar a la API y devolver el usuario', async () => {
    const usuario = { id: 1, nombre: 'Test', correo: 'test@reporteros.uy', rol: 'editor', activo: true };
    mockApiGet.mockResolvedValue({ data: usuario });

    const resultado = await authService.me();

    expect(mockApiGet).toHaveBeenCalledWith('/api/v1/auth/me');
    expect(resultado.id).toBe(1);
  });

  it('logout debe eliminar el token', async () => {
    await authService.logout();

    expect(mockEliminarToken).toHaveBeenCalled();
  });

  it('tieneToken debe devolver true si hay token', async () => {
    mockObtenerToken.mockResolvedValue('fake-token');

    const resultado = await authService.tieneToken();

    expect(resultado).toBe(true);
  });

  it('tieneToken debe devolver false si no hay token', async () => {
    mockObtenerToken.mockResolvedValue(null);

    const resultado = await authService.tieneToken();

    expect(resultado).toBe(false);
  });
});
