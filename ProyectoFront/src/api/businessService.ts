import { ENDPOINTS } from './endpoints';
import type { Business, Negocio } from '../types/negocio';

/**
 * Llama al endpoint para obtener el negocio del usuario autenticado.
 * Requiere que el usuario esté logueado (envía la cookie de sesión).
 */
export const getMyBusiness = async (): Promise<Negocio | null> => {
    const response = await fetch(ENDPOINTS.NEGOCIOS.GET_MY_NEGOCIO, {
        credentials: 'include', // ¡Importante! Envía la cookie de sesión.
    });

    if (!response.ok) {
        // Si el estado es 404 (No Encontrado) o 401 (No Autorizado), no es un error fatal.
        // Simplemente significa que el usuario no tiene un negocio o no está autenticado.
        if (response.status === 404 || response.status === 401) {
            return null;
        }
        // Para otros errores (ej. 500), sí intentamos leer el cuerpo del error.
        const errorData = await response.json();
        throw new Error(errorData.message || 'Error al obtener el negocio del usuario');
    }

    return response.json();
};

/**
 * Llama al endpoint para obtener todos los negocios.
 */
export const getAllBusinesses = async (): Promise<Business[]> => {
  const response = await fetch(ENDPOINTS.NEGOCIOS.GET_ALL);

  if (!response.ok) {
    const errorData = await response.json();
    throw new Error(errorData.message || 'Error al obtener los negocios');
  }

  return response.json();
};
