using WebApp_Backend.DTOs.PedidosItemsDTOs;

namespace WebApp_Backend.DTOs.PedidosNegocioDTOs
{
    public class PedidoNegocioDto
    {
        public int PedidoNegocioId { get; set; }
        public int PedidoId { get; set; }
        public DateTime FechaPedido { get; set; }
        public ClienteDto Cliente { get; set; }
        public decimal TotalNegocio { get; set; }
        public string Estado { get; set; }
        public List<PedidoItemNegocioDto> Items { get; set; }
    }
}
