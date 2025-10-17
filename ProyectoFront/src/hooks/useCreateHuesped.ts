  import { useState } from 'react';
  import { createHuesped as createHuespedApi } from '../api/huespedService';
  import type { Huesped } from '../types/huesped.ts';

  export function useCreateHuesped() {
    const [estaCreando, setEstaCreando] = useState<boolean>(false);
    const [error, setError] = useState<string | null>(null);

    const ejecutar = async (huespedData: Huesped) => {
      setEstaCreando(true);
      setError(null);

      try {
        const resultado = await createHuespedApi(huespedData);
        setEstaCreando(false);
        return resultado;
      } catch (err: any) {
        setError(err.message || 'Ocurrió un error');
        setEstaCreando(false);
        throw err;
      }
    };

    return { ejecutar, estaCreando, error };
  }