
import { useState, useEffect } from 'react';
import { useAuth } from '../../context/AuthContext';
import { registerNegocio } from '../../api/negocioService';
import type { RegisterNegocioDto } from '../../types/negocio';
import styles from './Panels.module.css';

type ErrorState = Record<string, string[] | string | undefined>;

export const RegisterBusinessPanel = () => {
  const { user } = useAuth();

  // Estado para los campos del negocio
  const [formData, setFormData] = useState<RegisterNegocioDto>({
    nombre: '',
    descripcion: '',
    direccion: '',
    telefono: '',
  });
  const [imagen, setImagen] = useState<File | null>(null);
  const [imagePreview, setImagePreview] = useState<string | null>(null);

  // Estado para la UI
  const [loading, setLoading] = useState(false);
  const [errors, setErrors] = useState<ErrorState | null>(null);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
    if (errors && errors[name]) {
      setErrors(prev => {
        const newErrors = { ...prev };
        delete newErrors[name];
        return newErrors;
      });
    }
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) {
      setImagen(file);
      const reader = new FileReader();
      reader.onloadend = () => {
        setImagePreview(reader.result as string);
      };
      reader.readAsDataURL(file);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!imagen) {
        setErrors({ imagen: "La imagen del negocio es requerida." });
        return;
    }
    if (!user?.id) {
        setErrors({ form: "Debes estar autenticado para registrar un negocio." });
        return;
    }

    setLoading(true);
    setErrors(null);

    try {
      const result = await registerNegocio(formData, imagen, user.id);
      console.log('REGISTRO EXITOSO:', result);
      alert('¡Petición enviada! Tu negocio ha sido registrado y está pendiente de aprobación.');
      // Aquí podríamos cerrar el modal y actualizar el estado del usuario/negocio en AuthContext
    } catch (err: any) {
      console.error('ERROR EN EL REGISTRO:', err);
      const apiErrors: ErrorState = {};
      if (err.errors) {
        for (const key in err.errors) {
          apiErrors[key.toLowerCase()] = err.errors[key];
        }
      } else if (err.message) {
        apiErrors.form = err.message;
      } else {
        apiErrors.form = "Ocurrió un error inesperado.";
      }
      setErrors(apiErrors);
      alert('Error al registrar el negocio. Revisa los campos y vuelve a intentarlo.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      {/* Sección de datos del propietario (solo lectura) */}
      <div className={styles.settingsSection}>
        <h3 className={styles.settingsSectionTitle}>Datos del Propietario</h3>
        <div className={styles.formRow}>
          <div className={`${styles.formGroup} ${styles.formCol}`}>
            <label className={styles.formLabel}>Nombre</label>
            <input type="text" className={styles.formInput} value={user?.nombre || ''} readOnly />
          </div>
          <div className={`${styles.formGroup} ${styles.formCol}`}>
            <label className={styles.formLabel}>Apellido</label>
            <input type="text" className={styles.formInput} value={user?.apellido || ''} readOnly />
          </div>
        </div>
        <div className={styles.formGroup}>
          <label className={styles.formLabel}>Email</label>
          <input type="email" className={styles.formInput} value={user?.email || ''} readOnly />
        </div>
        <div className={styles.formGroup}>
          <label className={styles.formLabel}>Teléfono</label>
          <input type="tel" className={styles.formInput} value={user?.telefono || ''} readOnly />
        </div>
      </div>

      {/* Sección de datos del negocio (editable) */}
      <div className={styles.settingsSection}>
        <h3 className={styles.settingsSectionTitle}>Datos del Negocio</h3>
        <div className={styles.formGroup}>
          <label htmlFor="nombre" className={styles.formLabel}>Nombre del Negocio</label>
          <input type="text" id="nombre" name="nombre" value={formData.nombre} onChange={handleChange} className={styles.formInput} required />
          {errors?.nombre && <div style={{color: 'var(--error-color)', fontSize: '12px', marginTop: '4px'}}>{errors.nombre}</div>}
        </div>

        <div className={styles.formGroup}>
          <label htmlFor="descripcion" className={styles.formLabel}>Descripción</label>
          <textarea id="descripcion" name="descripcion" value={formData.descripcion} onChange={handleChange} className={styles.formInput} style={{height: '100px'}} required />
          {errors?.descripcion && <div style={{color: 'var(--error-color)', fontSize: '12px', marginTop: '4px'}}>{errors.descripcion}</div>}
        </div>

        <div className={styles.formGroup}>
          <label htmlFor="direccion" className={styles.formLabel}>Dirección</label>
          <input type="text" id="direccion" name="direccion" value={formData.direccion} onChange={handleChange} className={styles.formInput} required />
          {errors?.direccion && <div style={{color: 'var(--error-color)', fontSize: '12px', marginTop: '4px'}}>{errors.direccion}</div>}
        </div>

        <div className={styles.formGroup}>
          <label htmlFor="telefono" className={styles.formLabel}>Teléfono del Local</label>
          <input type="tel" id="telefono" name="telefono" value={formData.telefono} onChange={handleChange} className={styles.formInput} required />
          {errors?.telefono && <div style={{color: 'var(--error-color)', fontSize: '12px', marginTop: '4px'}}>{errors.telefono}</div>}
        </div>

        <div className={styles.formGroup}>
          <label htmlFor="imagen" className={styles.formLabel}>Logo o Imagen del Negocio</label>
          <input type="file" id="imagen" name="imagen" onChange={handleFileChange} className={styles.formInput} accept="image/*" required />
          {imagePreview && <img src={imagePreview} alt="Previsualización" style={{width: '100px', height: '100px', marginTop: '1rem', borderRadius: '8px'}}/>}
          {errors?.imagen && <div style={{color: 'var(--error-color)', fontSize: '12px', marginTop: '4px'}}>{errors.imagen}</div>}
        </div>

        {errors?.form && <div style={{color: 'var(--error-color)', fontSize: '12px', marginTop: '4px'}}>{errors.form as string}</div>}
      </div>

      <button type="submit" className={styles.btn} disabled={loading}>
        {loading ? 'Enviando Petición...' : 'Registrar Mi Negocio'}
      </button>
    </form>
  );
};
