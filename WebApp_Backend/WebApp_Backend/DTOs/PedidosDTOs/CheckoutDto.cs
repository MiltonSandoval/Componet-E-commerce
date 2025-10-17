using WebApp_Backend.DTOs.FacturasDTOs;

namespace WebApp_Backend.DTOs.PedidosDTOs
{
    public class CheckoutDto
    {
        public int CarritoId { get; set; }
        public MetodoPagoEnum MetodoPago { get; set; }
        public DatosFacturaDto DatosFactura { get; set; }
        public string DireccionEntrega { get; set; }
        public int? UsuarioId { get; set; }
    }
}
