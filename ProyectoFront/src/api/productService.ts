import { ENDPOINTS } from './endpoints';
import type { Product } from '../types/product';

/**
 * Llama al endpoint para obtener todos los productos.
 */
export const getAllProducts = async (): Promise<Product[]> => {
  const response = await fetch(ENDPOINTS.PRODUCTOS.GET_ALL);

  if (!response.ok) {
    const errorData = await response.json();
    throw new Error(errorData.message || 'Error al obtener los productos');
  }

  return response.json();
};
