import React, {
  createContext,
  useContext,
  useEffect,
  useState,
  ReactNode,
} from 'react';
import { authService } from '../services/authService';
import { obtenerToken, eliminarToken } from '../api';
import { AuthState } from '../types';

const SEGUNDOS_MARGEN_EXPIRACION = 60;

/**
 * Decodifica el payload del JWT sin verificar la firma y determina si ya expiró.
 * Se usa para evitar llamar al servidor con un token claramente vencido.
 */
function tokenEstaExpirado(token: string): boolean {
  try {
    const payload = token.split('.')[1];
    if (!payload) return true;
    const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
    const json = decodeURIComponent(
      atob(base64)
        .split('')
        .map((c) => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
        .join('')
    );
    const { exp } = JSON.parse(json);
    if (!exp) return true;
    return Date.now() / 1000 >= exp - SEGUNDOS_MARGEN_EXPIRACION;
  } catch {
    return true;
  }
}

const AuthContext = createContext<{
  state: AuthState;
  login: (email: string, password: string) => Promise<void>;
  registro: (
    nombre: string,
    email: string,
    password: string,
    confirmPassword: string
  ) => Promise<void>;
  logout: () => Promise<void>;
  checkAuth: () => Promise<void>;
} | null>(null);

export function useAuth() {
  const contexto = useContext(AuthContext);
  if (!contexto) {
    throw new Error('useAuth debe usarse dentro de AuthProvider');
  }
  return contexto;
}

interface AuthProviderProps {
  children: ReactNode;
}

export function AuthProvider({ children }: AuthProviderProps) {
  const [state, setState] = useState<AuthState>({
    token: null,
    usuario: null,
    isAuthenticated: false,
    isLoading: true,
  });

  const login = async (email: string, password: string) => {
    setState((prev) => ({ ...prev, isLoading: true }));
    try {
      const respuesta = await authService.login({ email, password });
      setState({
        token: respuesta.token,
        usuario: respuesta.usuario,
        isAuthenticated: true,
        isLoading: false,
      });
    } catch (error) {
      setState((prev) => ({ ...prev, isLoading: false }));
      throw error;
    }
  };

  const registro = async (
    nombre: string,
    email: string,
    password: string,
    confirmPassword: string
  ) => {
    setState((prev) => ({ ...prev, isLoading: true }));
    try {
      await authService.registro({
        nombre,
        email,
        password,
        confirmPassword,
      });
      setState((prev) => ({ ...prev, isLoading: false }));
    } catch (error) {
      setState((prev) => ({ ...prev, isLoading: false }));
      throw error;
    }
  };

  const logout = async () => {
    await authService.logout();
    setState({
      token: null,
      usuario: null,
      isAuthenticated: false,
      isLoading: false,
    });
  };

  const checkAuth = async () => {
    try {
      const token = await obtenerToken();
      if (token) {
        if (tokenEstaExpirado(token)) {
          await eliminarToken();
          setState({
            token: null,
            usuario: null,
            isAuthenticated: false,
            isLoading: false,
          });
          return;
        }
        const usuario = await authService.me();
        setState({
          token,
          usuario,
          isAuthenticated: true,
          isLoading: false,
        });
      } else {
        setState({
          token: null,
          usuario: null,
          isAuthenticated: false,
          isLoading: false,
        });
      }
    } catch {
      await eliminarToken();
      setState({
        token: null,
        usuario: null,
        isAuthenticated: false,
        isLoading: false,
      });
    }
  };

  useEffect(() => {
    const init = async () => {
      await checkAuth();
    };
    void init();
  }, []);

  return (
    <AuthContext.Provider value={{ state, login, registro, logout, checkAuth }}>
      {children}
    </AuthContext.Provider>
  );
}
