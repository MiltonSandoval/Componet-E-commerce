
import { useState } from 'react';
import styles from './Panels.module.css';

export const PaymentPanel = () => {
  const [cardData, setCardData] = useState({
    cardNumber: '',
    cardName: '',
    expMonth: '',
    expYear: '',
    cvv: '',
    postalCode: '',
  });

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    // Lógica para formatear/validar mientras se escribe (ej. solo números)
    let processedValue = value;
    if (name === 'cardNumber' || name === 'expMonth' || name === 'expYear' || name === 'cvv' || name === 'postalCode') {
      processedValue = value.replace(/[^0-9]/g, '');
    }

    setCardData(prev => ({ ...prev, [name]: processedValue }));
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    console.log('Guardando tarjeta:', cardData);
    alert('Funcionalidad para guardar tarjeta pendiente de implementación.');
  };

  const handleAddCard = () => {
    alert('Funcionalidad para añadir otra tarjeta pendiente de implementación.');
  };

  return (
    <form onSubmit={handleSubmit}>
      <div className={styles.settingsSection}>
        <h3 className={styles.settingsSectionTitle}>Añadir Nueva Tarjeta</h3>
        
        {/* Representación visual de la tarjeta */}
        <div className={styles.creditCard}>
          <div className={styles.cardChip}></div>
          
          <div className={styles.cardInputGroup}>
            <label className={styles.cardLabel} htmlFor="cardNumber">Número de Tarjeta</label>
            <input
              type="text"
              id="cardNumber"
              name="cardNumber"
              className={styles.cardInput}
              placeholder="•••• •••• •••• ••••"
              value={cardData.cardNumber}
              onChange={handleChange}
              maxLength={16}
              required
            />
          </div>

          <div className={styles.cardInputGroup}>
            <label className={styles.cardLabel} htmlFor="cardName">Nombre Completo</label>
            <input
              type="text"
              id="cardName"
              name="cardName"
              className={styles.cardInput}
              placeholder="Nombre como aparece en la tarjeta"
              value={cardData.cardName}
              onChange={handleChange}
              required
            />
          </div>

          <div className={styles.cardRow}>
            <div className={`${styles.cardInputGroup} ${styles.cardCol}`}>
              <label className={styles.cardLabel} htmlFor="expMonth">Exp. Mes</label>
              <input
                type="text"
                id="expMonth"
                name="expMonth"
                className={styles.cardInput}
                placeholder="MM"
                value={cardData.expMonth}
                onChange={handleChange}
                maxLength={2}
                required
              />
            </div>
            <div className={`${styles.cardInputGroup} ${styles.cardCol}`}>
              <label className={styles.cardLabel} htmlFor="expYear">Exp. Año</label>
              <input
                type="text"
                id="expYear"
                name="expYear"
                className={styles.cardInput}
                placeholder="AA"
                value={cardData.expYear}
                onChange={handleChange}
                maxLength={2}
                required
              />
            </div>
            <div className={`${styles.cardInputGroup} ${styles.cardCol}`}>
              <label className={styles.cardLabel} htmlFor="cvv">CVV</label>
              <input
                type="text"
                id="cvv"
                name="cvv"
                className={styles.cardInput}
                placeholder="•••"
                value={cardData.cvv}
                onChange={handleChange}
                maxLength={3}
                required
              />
            </div>
          </div>
        </div>

        {/* Campo de Código Postal fuera de la tarjeta visual */}
        <div className={styles.formGroup}>
          <label className={styles.formLabel} htmlFor="postalCode">Código Postal</label>
          <input 
            type="text" 
            className={styles.formInput} 
            id="postalCode" 
            name="postalCode"
            value={cardData.postalCode}
            onChange={handleChange}
            placeholder="Tu código postal"
            maxLength={10}
            required
          />
        </div>

      </div>
      <div style={{ display: 'flex', gap: '1rem' }}>
        <button type="submit" className={styles.btn}>Guardar Tarjeta</button>
        <button type="button" className={styles.btn} style={{ background: 'var(--bg-color)', color: 'var(--text-color)' }} onClick={handleAddCard}>Añadir otra</button>
      </div>
    </form>
  );
};
