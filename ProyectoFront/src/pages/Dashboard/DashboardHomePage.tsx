import { useAuth } from '../../context/AuthContext';
import styles from './DashboardHomePage.module.css';
import { MapPin, Phone, Info } from 'react-feather';

export const DashboardHomePage = () => {
    const { negocio } = useAuth();

    if (!negocio) {
        return <div>Cargando información del negocio...</div>;
    }

    return (
        <div className={styles.homeContainer}>
            <h2 className={styles.welcomeTitle}>Bienvenido al panel de tu negocio</h2>
            <p className={styles.welcomeSubtitle}>Aquí puedes gestionar todo lo relacionado con {negocio.nombre}.</p>

            <div className={styles.businessCard}>
                <div className={styles.cardHeader}>
                    <h3>{negocio.nombre}</h3>
                    <span className={`${styles.status} ${negocio.estado === 'Aprobado' ? styles.aprobado : styles.pendiente}`}>
                        {negocio.estado}
                    </span>
                </div>
                <div className={styles.cardBody}>
                    <div className={styles.infoItem}>
                        <Info size={18} />
                        <p>{negocio.detalles}</p>
                    </div>
                    <div className={styles.infoItem}>
                        <MapPin size={18} />
                        <span>{negocio.ubicacion}</span>
                    </div>
                    <div className={styles.infoItem}>
                        <Phone size={18} />
                        <span>{negocio.telefonoNegocio}</span>
                    </div>
                </div>
                <div className={styles.cardFooter}>
                    <p>ID de Negocio: {negocio.negocioId}</p>
                </div>
            </div>

            {/* Próximamente: Gráficos y estadísticas */}
            <div className={styles.statsPlaceholder}>
                <h4>Estadísticas de Rendimiento</h4>
                <p>(Próximamente)</p>
            </div>
        </div>
    );
};
