namespace WebApp_Backend.DTOs.DashboardDTOs
{
    public class DashboardPedidosDto
    {
        public int Pendientes { get; set; }
        public int Confirmados { get; set; }
        public int Enviados { get; set; }
        public int Entregados { get; set; }
        public int Rechazados { get; set; }
        public int Total => Pendientes + Confirmados + Enviados + Entregados + Rechazados;
    }
}
