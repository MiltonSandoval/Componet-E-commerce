
import { useState, useEffect } from 'react';
import { useAuth } from '../../context/AuthContext';
import styles from './Panels.module.css';

export const SecurityPanel = () => {
  const { user } = useAuth();

  const [userInfo, setUserInfo] = useState({ nombre: '', apellido: '', email: '' });
  const [passwords, setPasswords] = useState({
    currentPassword: '',
    newPassword: '',
    confirmPassword: '',
  });

  useEffect(() => {
    if (user) {
      setUserInfo({
        nombre: user.nombre || '',
        apellido: user.apellido || '',
        email: user.email || '',
      });
    }
  }, [user]);

  const handlePasswordChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setPasswords(prev => ({ ...prev, [name]: value }));
  };

  const handleEmailChangeClick = () => {
    alert('Funcionalidad para cambiar email pendiente de implementación.');
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (passwords.newPassword !== passwords.confirmPassword) {
      alert('La nueva contraseña y la confirmación no coinciden.');
      return;
    }
    // Lógica para actualizar la contraseña en el backend
    console.log('Cambiando contraseña...', passwords);
    alert('Funcionalidad para cambiar contraseña pendiente de implementación.');
  };

  return (
    <form onSubmit={handleSubmit}>
      <div className={styles.settingsSection}>
        <h3 className={styles.settingsSectionTitle}>Información de la Cuenta</h3>
        <div className={styles.formRow}>
          <div className={`${styles.formGroup} ${styles.formCol}`}>
            <label className={styles.formLabel}>Nombre</label>
            <input 
              type="text" 
              className={styles.formInput} 
              value={userInfo.nombre}
              readOnly
            />
          </div>
          <div className={`${styles.formGroup} ${styles.formCol}`}>
            <label className={styles.formLabel}>Apellido</label>
            <input 
              type="text" 
              className={styles.formInput} 
              value={userInfo.apellido}
              readOnly
            />
          </div>
        </div>
        <div className={styles.formGroup}>
          <label className={styles.formLabel}>Correo Electrónico</label>
          <div style={{ display: 'flex', gap: '1rem', alignItems: 'center' }}>
            <input 
              type="email" 
              className={styles.formInput} 
              value={userInfo.email}
              readOnly
            />
            <button type="button" className={styles.btn} style={{ width: 'auto', flexShrink: 0 }} onClick={handleEmailChangeClick}>
              Cambiar
            </button>
          </div>
        </div>
      </div>

      <div className={styles.settingsSection}>
        <h3 className={styles.settingsSectionTitle}>Cambiar Contraseña</h3>
        <div className={styles.formGroup}>
          <label className={styles.formLabel} htmlFor="currentPassword">Contraseña Actual</label>
          <input 
            type="password"
            className={styles.formInput}
            id="currentPassword"
            name="currentPassword"
            value={passwords.currentPassword}
            onChange={handlePasswordChange}
            placeholder="••••••••"
          />
        </div>
        <div className={styles.formGroup}>
          <label className={styles.formLabel} htmlFor="newPassword">Nueva Contraseña</label>
          <input 
            type="password"
            className={styles.formInput}
            id="newPassword"
            name="newPassword"
            value={passwords.newPassword}
            onChange={handlePasswordChange}
            placeholder="••••••••"
          />
        </div>
        <div className={styles.formGroup}>
          <label className={styles.formLabel} htmlFor="confirmPassword">Confirmar Nueva Contraseña</label>
          <input 
            type="password"
            className={styles.formInput}
            id="confirmPassword"
            name="confirmPassword"
            value={passwords.confirmPassword}
            onChange={handlePasswordChange}
            placeholder="••••••••"
          />
        </div>
      </div>
      <button type="submit" className={styles.btn}>Actualizar Contraseña</button>
    </form>
  );
};
