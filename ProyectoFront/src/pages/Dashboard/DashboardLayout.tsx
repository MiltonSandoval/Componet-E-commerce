import { Outlet } from 'react-router-dom';
import { Sidebar } from '../../components/layout/Sidebar';
import styles from './DashboardLayout.module.css';
import { useAuth } from '../../context/AuthContext'; // 1. Importar el hook

export const DashboardLayout = () => {
    const { negocio } = useAuth(); // 2. Usar el hook para obtener los datos del negocio

    // 3. Usar el nombre del negocio del contexto, con un fallback por si acaso
    const businessName = negocio?.nombre || "Mi Negocio";

    return (
        <div className={styles.dashboardLayout}>
            <Sidebar />
            <main className={styles.mainContent}>
                <header className={styles.header}>
                    <h1 className={styles.businessTitle}>
                        {businessName}
                    </h1>
                </header>
                {/* Aquí se renderizarán las páginas anidadadas (Dashboard, Productos, etc.) */}
                <Outlet />
            </main>
        </div>
    );
};
