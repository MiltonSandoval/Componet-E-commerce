namespace WebApp_Backend.DTOs.PedidosDTOs
{
    public class PedidoHistorialDto
    {
        public int PedidoId { get; set; }
        public DateTime FechaPedido { get; set; }
        public decimal MontoTotal { get; set; }
        public string EstadoGeneral { get; set; }
        public int CantidadNegocios { get; set; }
        public int CantidadItems { get; set; }
    }
}
