import { ENDPOINTS } from './endpoints';
import type { Category } from '../types/category';

/**
 * Llama al endpoint para obtener todas las categorías.
 */
export const getAllCategories = async (): Promise<Category[]> => {
  const response = await fetch(ENDPOINTS.CATEGORIAS.GET_ALL);

  if (!response.ok) {
    const errorData = await response.json();
    throw new Error(errorData.message || 'Error al obtener las categorías');
  }

  return response.json();
};
