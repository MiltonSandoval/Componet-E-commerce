#nullable disable
namespace WebApp_Backend.Models
{
    public enum EstadoPedido
    {
        Pendiente,
        Confirmado,
        Enviado,
        Recibido,
        Cancelado
    }

    public class Pedido
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int PagoId { get; set; }
        public DateTime FechaPedido { get; set; }
        public decimal MontoTotal { get; set; }
        public string DireccionEnvio { get; set; }
        public MetodoPagoEnum MetodoPago { get; set; }
        public EstadoPedido? EstadoGeneral { get; set; }


        public Usuario Usuario { get; set; }
        public Pago Pago { get; set; }
        public ICollection<PedidoNegocio> PedidoNegocios { get; set; }
    }
}