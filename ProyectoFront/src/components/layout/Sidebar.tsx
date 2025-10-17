import { NavLink, useNavigate } from 'react-router-dom';
import styles from './Sidebar.module.css';
import {
    Layout, 
    ShoppingCart, 
    Package, 
    BarChart2, 
    DollarSign, 
    Star, 
    Users, 
    Settings, 
    LogOut
} from 'react-feather';
import { useAuth } from '../../context/AuthContext'; // Importar el hook

const navItems = [
    { to: '/negocio/dashboard', icon: Layout, label: 'Dashboard' },
    { to: '/negocio/pedidos', icon: ShoppingCart, label: 'Pedidos' },
    { to: '/negocio/productos', icon: Package, label: 'Productos' },
    { to: '/negocio/inventario', icon: BarChart2, label: 'Inventario' },
    { to: '/negocio/ventas', icon: DollarSign, label: 'Ventas' },
    { to: '/negocio/resenas', icon: Star, label: 'Reseñas' },
    { to: '/negocio/trabajadores', icon: Users, label: 'Trabajadores' },
    { to: '/negocio/configuracion', icon: Settings, label: 'Configuración' },
];

export const Sidebar = () => {
    const { handleLogout } = useAuth(); // Obtener la función de logout
    const navigate = useNavigate();

    const onLogoutClick = async () => {
        await handleLogout();
        navigate('/'); // Redirigir al home después del logout
    };

    return (
        <nav className={styles.sidebar}>
            <div className={styles.sidebarHeader}>
                <NavLink to="/">CompoNet</NavLink> {/* Enlace al home */}
            </div>
            <ul className={styles.navList}>
                {navItems.map((item) => (
                    <li key={item.to} className={styles.navItem}>
                        <NavLink 
                            to={item.to} 
                            end={item.to === '/negocio/dashboard'} // `end` para que no coincida con otras rutas
                            className={({ isActive }) => isActive ? `${styles.navLink} ${styles.active}` : styles.navLink}
                        >
                            <item.icon className={styles.navIcon} />
                            <span>{item.label}</span>
                        </NavLink>
                    </li>
                ))}
            </ul>
            <div className={styles.sidebarFooter}>
                <button onClick={onLogoutClick} className={styles.logoutButton}>
                    <LogOut className={styles.navIcon} />
                    <span>Cerrar Sesión</span>
                </button>
            </div>
        </nav>
    );
};
