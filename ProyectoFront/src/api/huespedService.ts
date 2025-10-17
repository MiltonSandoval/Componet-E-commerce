  import { ENDPOINTS } from "./endpoints.ts";
  import type { Huesped } from "../types/huesped.ts";


  export async function createHuesped(huespedData: Huesped): Promise<any> {
    const response = await fetch(ENDPOINTS.HUESPEDES.CREATE, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(huespedData),
    });

    if (!response.ok) {
      throw new Error('Error al crear el huésped');
    }

    return response.json();
  }