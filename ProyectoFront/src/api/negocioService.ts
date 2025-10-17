import { ENDPOINTS } from './endpoints';
import type { RegisterNegocioDto } from '../types/negocio';

/**
 * Llama al endpoint para registrar un nuevo negocio.
 */
export const registerNegocio = async (
  negocioData: RegisterNegocioDto, 
  imagen: File, 
  usuarioId: number
) => {
  
  const formData = new FormData();
  formData.append('Nombre', negocioData.nombre);
  formData.append('Detalles', negocioData.descripcion);
  formData.append('Ubicacion', negocioData.direccion);
  formData.append('TelefonoNegocio', negocioData.telefono);
  formData.append('ImagenPerfil', imagen);

  const response = await fetch(ENDPOINTS.NEGOCIOS.REGISTER(usuarioId), {
    method: 'POST',
    headers: {
      // NO agregamos 'Content-Type': el navegador lo hará por nosotros con el boundary correcto para FormData
    },
    body: formData,
    credentials: 'include', // ¡Importante! Envía la cookie de sesión.
  });

  const responseData = await response.json();

  if (!response.ok) {
    // Si la respuesta no es OK, lanzamos el objeto de error que viene del backend
    throw responseData;
  }

  return responseData;
};

/**
 * Llama al endpoint para obtener el negocio del usuario autenticado.
 */
export const getMyBusiness = async () => {
  const response = await fetch(ENDPOINTS.NEGOCIOS.GET_MY_NEGOCIO, {
    method: 'GET',
    headers: {
      'Content-Type': 'application/json',
    },
    credentials: 'include', // ¡Importante! Envía la cookie de sesión.
  });

  if (!response.ok) {
    // Si la respuesta no es OK (ej. 404 Not Found), lanzamos un error
    // para que el componente que llama pueda manejarlo.
    throw new Error('Negocio no encontrado o error en la petición.');
  }

  const responseData = await response.json();
  return responseData;
};