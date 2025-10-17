using WebApp_Backend.DTOs.PedidosItemsDTOs;

namespace WebApp_Backend.DTOs.PedidosNegocioDTOs
{
    public class PedidoNegocioDetalleDto
    {
        public string NombreNegocio { get; set; }
        public string Estado { get; set; }
        public List<PedidoItemDetalleDto> Items { get; set; }
    }
}
