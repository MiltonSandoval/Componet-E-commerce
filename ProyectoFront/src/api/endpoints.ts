const API_DOMAIN = 'https://localhost:7258'; // Dominio base del backend
const API_BASE_URL = `${API_DOMAIN}/api`; // URL para los endpoints de la API

export { API_DOMAIN }; // Exportamos el dominio para usarlo en las imágenes

export const ENDPOINTS = {
    USUARIOS: {
        REGISTER: `${API_BASE_URL}/usuarios/register`,
        LOGIN: `${API_BASE_URL}/usuarios/login`,
        LOGOUT: `${API_BASE_URL}/usuarios/logout`,
        GOOGLE_LOGIN: `${API_BASE_URL}/usuarios/google-login`,
        ME: `${API_BASE_URL}/usuarios/me`,
    },
    NEGOCIOS: {
        REGISTER: (usuarioId: number) => `${API_BASE_URL}/negocios/${usuarioId}`,
        GET_ALL: `${API_BASE_URL}/Publico/negocios/principales`,
        GET_MY_NEGOCIO: `${API_BASE_URL}/negocios/me`,
    },
    PRODUCTOS: {
        GET_ALL: `${API_BASE_URL}/Publico/productos/principales`,
    },
    CATEGORIAS: {
        GET_ALL: `${API_BASE_URL}/Publico/categorias/principales`,
    },
    // Aquí se podrán añadir otros recursos en el futuro (ej. HUESPEDES, etc.)
};