using WebApp_Backend.DTOs.PedidosNegocioDTOs;

namespace WebApp_Backend.DTOs.PedidosDTOs
{
    public class PedidoDetalleDto
    {
        public int PedidoId { get; set; }
        public DateTime FechaPedido { get; set; }
        public string EstadoGeneral { get; set; }
        public decimal MontoTotal { get; set; }
        public string DireccionEnvio { get; set; }
        public string MetodoPago { get; set; }
        public List<PedidoNegocioDetalleDto> PaquetesPorNegocio { get; set; }
    }
}
