  import { useState } from 'react';
  import { useCreateHuesped } from '../../hooks/useCreateHuesped';
  import type { Huesped } from '../../types/huesped.ts';

  // Definimos un estado inicial para limpiar el formulario fácilmente
  const estadoInicialFormulario: Huesped = {
    Nombre: '',
    Apellido: '',
    CarnetIdentidad: '',
    PaisId: 0,
    Telefono: '',
    Email: '',
  };

  export function CrearHuespedPage() {
    // Estado para manejar los datos del formulario
    const [formData, setFormData] = useState<Huesped>(estadoInicialFormulario);

    // Nuestro hook con toda la lógica de creación
    const { ejecutar, estaCreando, error } = useCreateHuesped();

    // Función que se ejecuta cada vez que el usuario escribe en un input
    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
      const { name, value } = e.target;
      setFormData(prev => ({
        ...prev,
        [name]: name === 'PaisId' ? parseInt(value, 10) || 0 : value,
      }));
    };

    // Función que se ejecuta al enviar el formulario
    const handleSubmit = async (e: React.FormEvent) => {
      e.preventDefault(); // Evita que la página se recargue
      try {
        const resultado = await ejecutar(formData);
        alert('¡Huésped creado con éxito!');
        console.log('Respuesta del servidor:', resultado);
        setFormData(estadoInicialFormulario); // Limpiamos el formulario
      } catch (err) {
        // El error ya se muestra en la UI, pero lo logueamos en consola
        console.error(err);
      }
    };

    return (
      <div style={{ padding: '2rem' }}>
        <h1>Crear Nuevo Huésped</h1>
        <form onSubmit={handleSubmit}>
          {/* Un input para cada campo del DTO */}
          <div style={{ marginBottom: '1rem' }}>
            <label>Nombre: </label>
            <input name="Nombre" value={formData.Nombre} onChange={handleChange} required />
          </div>
          <div style={{ marginBottom: '1rem' }}>
            <label>Apellido: </label>
            <input name="Apellido" value={formData.Apellido} onChange={handleChange} required />
          </div>
          <div style={{ marginBottom: '1rem' }}>
            <label>Carnet de Identidad: </label>
            <input name="CarnetIdentidad" value={formData.CarnetIdentidad} onChange={handleChange} required
  />
          </div>
          <div style={{ marginBottom: '1-rem' }}>
            <label>ID del País: </label>
            <input type="number" name="PaisId" value={formData.PaisId} onChange={handleChange} required />
          </div>
          <div style={{ marginBottom: '1rem' }}>
            <label>Teléfono: </label>
            <input name="Telefono" value={formData.Telefono} onChange={handleChange} required />
          </div>
          <div style={{ marginBottom: '1rem' }}>
            <label>Email: </label>
            <input type="email" name="Email" value={formData.Email} onChange={handleChange} required />
          </div>

          <button type="submit" disabled={estaCreando}>
            {estaCreando ? 'Creando...' : 'Crear Huésped'}
          </button>
        </form>

        {/* Mostramos un mensaje de error si la creación falla */}
        {error && <p style={{ color: 'red' }}>Error: {error}</p>}
      </div>
    );
  }