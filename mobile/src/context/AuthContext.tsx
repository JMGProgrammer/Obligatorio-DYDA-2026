import React, {
  createContext,
  useContext,
  useEffect,
  useState,
  ReactNode,
} from 'react';
import { authService } from '../services/authService';
import { AuthState } from '../types';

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
      const tieneToken = await authService.tieneToken();
      if (tieneToken) {
        const usuario = await authService.me();
        const { obtenerToken } = await import('../api');
        const token = await obtenerToken();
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
