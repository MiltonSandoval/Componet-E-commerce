import { createBrowserRouter } from "react-router-dom";
import App from "../App";
import { CrearHuespedPage } from "../pages/Huesped/CrearHuespedPage";
import { HomePage } from "../pages/Home/HomePage";
import { DashboardLayout } from "../pages/Dashboard/DashboardLayout";
import { DashboardHomePage } from "../pages/Dashboard/DashboardHomePage";
import { DashboardPedidosPage } from "../pages/Dashboard/DashboardPedidosPage";
import { DashboardProductosPage } from "../pages/Dashboard/DashboardProductosPage";
import { DashboardInventarioPage } from "../pages/Dashboard/DashboardInventarioPage";
import { DashboardVentasPage } from "../pages/Dashboard/DashboardVentasPage";
import { DashboardResenasPage } from "../pages/Dashboard/DashboardResenasPage";
import { DashboardTrabajadoresPage } from "../pages/Dashboard/DashboardTrabajadoresPage";
import { DashboardConfiguracionPage } from "../pages/Dashboard/DashboardConfiguracionPage";
import { DispatchNegocioPage } from "../pages/DispatchNegocio/DispatchNegocioPage";

export const router = createBrowserRouter([
  {
    path: "/",
    element: <App />,
    children: [
      {
        index: true, // Esta ruta se renderizará en el Outlet de App cuando la ruta sea "/"
        element: <HomePage />,
      },
      {
        path: "/crear-huesped",
        element: <CrearHuespedPage />,
      },
      {
        path: "/dispatch-negocio",
        element: <DispatchNegocioPage />,
      },
      // Aquí puedes añadir más páginas en el futuro
    ],
  },
  {
    path: "/negocio",
    element: <DashboardLayout />,
    // Aquí irían rutas protegidas que verifiquen la autenticación y el rol de dueño de negocio
    children: [
        {
            path: "dashboard",
            element: <DashboardHomePage />,
        },
        {
            path: "pedidos",
            element: <DashboardPedidosPage />,
        },
        {
            path: "productos",
            element: <DashboardProductosPage />,
        },
        {
            path: "inventario",
            element: <DashboardInventarioPage />,
        },
        {
            path: "ventas",
            element: <DashboardVentasPage />,
        },
        {
            path: "resenas",
            element: <DashboardResenasPage />,
        },
        {
            path: "trabajadores",
            element: <DashboardTrabajadoresPage />,
        },
        {
            path: "configuracion",
            element: <DashboardConfiguracionPage />,
        },
    ]
  }
]);