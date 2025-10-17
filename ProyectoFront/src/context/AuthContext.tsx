import { createContext, useContext, useState, useEffect, ReactNode, useCallback } from 'react';
import { register as registerService, login as loginService, getMe, logout as logoutService } from '../api/authService';
import { getMyBusiness } from '../api/businessService';
import type { RegisterPayload, LoginPayload, User } from '../types/auth.types';
import type { Negocio } from '../types/negocio';

// 1. DEFINIMOS LOS ESTADOS DEL FLUJO DE AUTENTICACIÓN
type AuthFlowState = 'BIENVENIDA' | 'AUTENTICANDO' | 'NO_AUTENTICADO' | 'AUTENTICADO' | 'NAVEGANDO_COMO_INVITADO' | 'CERRANDO_SESION';

interface AuthState {
  user: User | null;
  negocio: Negocio | null;
  flowState: AuthFlowState;
}

interface AuthContextType extends AuthState {
  handleRegister: (payload: RegisterPayload) => Promise<any>;
  handleLogin: (payload: LoginPayload) => Promise<void>;
  handleLogout: () => Promise<void>;
  browseAsGuest: () => void;
  promptLogin: () => void;
  handleGoogleRedirect: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

const initialState: AuthState = {
  user: null,
  negocio: null,
  flowState: 'BIENVENIDA',
};

export const AuthProvider = ({ children }: { children: ReactNode }) => {
  const [state, setState] = useState<AuthState>(initialState);

  // Efecto para verificar la sesión inicial del usuario
  useEffect(() => {
    const checkAuthStatus = async () => {
      try {
        const user = await getMe();
        if (user) {
          setState(prevState => ({ ...prevState, user, flowState: 'AUTENTICADO' }));
        } else {
          setState(prevState => ({ ...prevState, user: null, negocio: null, flowState: 'NO_AUTENTICADO' }));
        }
      } catch (error) {
        console.error("Error al verificar la autenticación:", error);
        setState(prevState => ({ ...prevState, user: null, negocio: null, flowState: 'NO_AUTENTICADO' }));
      }
    };

    if (state.flowState === 'BIENVENIDA') {
      const timer = setTimeout(() => {
        checkAuthStatus();
      }, 1500);
      return () => clearTimeout(timer);
    }
  }, [state.flowState]);

  // --- NUEVO EFECTO ---
  // Se activa cuando el usuario se autentica, para buscar su negocio.
  useEffect(() => {
    const fetchBusinessData = async () => {
      if (state.user && !state.negocio) { // Solo si hay usuario y no hemos cargado ya el negocio
        try {
          const negocioData = await getMyBusiness();
          if (negocioData) {
            setState(prevState => ({ ...prevState, negocio: negocioData }));
          }
        } catch (error) {
          console.error("Error al obtener los datos del negocio:", error);
          // No es un error fatal, el usuario puede no tener negocio
        }
      }
    };

    fetchBusinessData();
  }, [state.user]); // Se ejecuta cada vez que el objeto 'user' cambia


  const handleLogin = useCallback(async (payload: LoginPayload) => {
    try {
      // 1. Hacemos login y solo guardamos los datos del usuario
      const userData = await loginService(payload);
      setState({ user: userData, negocio: null, flowState: 'AUTENTICADO' });
    } catch (error) {
      console.error("Error en el login:", error);
      throw error;
    }
  }, []);

  const handleGoogleRedirect = useCallback(() => {
    // Implementación futura...
  }, []);

  const handleRegister = async (payload: RegisterPayload) => {
    return await registerService(payload);
  };

  const handleLogout = async () => {
    setState(prevState => ({ ...prevState, flowState: 'CERRANDO_SESION' }));
    try {
      await logoutService();
    } catch (error) {
      console.error("Error al cerrar sesión en el backend:", error);
    } finally {
      setTimeout(() => {
        // Limpiamos todo el estado
        setState({ user: null, negocio: null, flowState: 'NAVEGANDO_COMO_INVITADO' });
      }, 1000);
    }
  };

  const browseAsGuest = () => {
    setState(prevState => ({ ...prevState, flowState: 'NAVEGANDO_COMO_INVITADO' }));
  };

  const promptLogin = () => {
    setState(prevState => ({ ...prevState, flowState: 'NO_AUTENTICADO' }));
  };

  const value = {
    ...state,
    handleRegister,
    handleLogin,
    handleLogout,
    browseAsGuest,
    promptLogin,
    handleGoogleRedirect,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth debe ser usado dentro de un AuthProvider');
  }
  return context;
};
