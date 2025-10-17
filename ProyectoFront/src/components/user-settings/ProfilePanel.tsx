
import { useState, useEffect } from 'react';
import { useAuth } from '../../context/AuthContext';
import styles from './Panels.module.css';

export const ProfilePanel = () => {
  const { user } = useAuth(); // Obtener el usuario del contexto de autenticación

  // Estado local para los campos del formulario
  const [formData, setFormData] = useState({
    nombre: '',
    apellido: '',
    email: '',
    numero: '',
  });

  // Efecto para rellenar el formulario cuando los datos del usuario estén disponibles
  useEffect(() => {
    if (user) {
      setFormData({
        nombre: user.nombre || '',
        apellido: user.apellido || '',
        email: user.email || '',
        numero: user.telefono || '', // Asumiendo que el campo se llama 'telefono' en el objeto User
      });
    }
  }, [user]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    // Aquí iría la lógica para actualizar los datos del usuario en el backend
    console.log('Datos a enviar:', formData);
    alert('Funcionalidad de guardado pendiente de implementación.');
  };

  return (
    <form onSubmit={handleSubmit}>
      <div className={styles.settingsSection}>
        <h3 className={styles.settingsSectionTitle}>Información Personal</h3>
        
        <div className={styles.formRow}>
          <div className={`${styles.formGroup} ${styles.formCol}`}>
            <label className={styles.formLabel} htmlFor="nombre">Nombre</label>
            <input 
              type="text" 
              className={styles.formInput} 
              id="nombre" 
              name="nombre"
              value={formData.nombre}
              onChange={handleChange}
              placeholder="Tu nombre"
            />
          </div>
          <div className={`${styles.formGroup} ${styles.formCol}`}>
            <label className={styles.formLabel} htmlFor="apellido">Apellido</label>
            <input 
              type="text" 
              className={styles.formInput} 
              id="apellido" 
              name="apellido"
              value={formData.apellido}
              onChange={handleChange}
              placeholder="Tu apellido"
            />
          </div>
        </div>

        <div className={styles.formGroup}>
          <label className={styles.formLabel} htmlFor="email">Correo Electrónico</label>
          <input 
            type="email" 
            className={styles.formInput} 
            id="email" 
            name="email"
            value={formData.email}
            onChange={handleChange}
            placeholder="tu@email.com"
            readOnly // El email se cambiará desde el panel de seguridad
          />
        </div>

        <div className={styles.formGroup}>
          <label className={styles.formLabel} htmlFor="numero">Número de Teléfono</label>
          <input 
            type="tel" 
            className={styles.formInput} 
            id="numero" 
            name="numero"
            value={formData.numero}
            onChange={handleChange}
            placeholder="+51 987 654 321"
          />
        </div>
      </div>
      <button type="submit" className={styles.btn}>Guardar Cambios</button>
    </form>
  );
};
