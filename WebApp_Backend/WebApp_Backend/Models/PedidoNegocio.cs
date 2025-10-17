#nullable disable
namespace WebApp_Backend.Models
{
    public enum EstadoPedidoNegocio
    {
        Pendiente,
        Confirmado,
        Enviado,
        Entregado,
        Rechazado
    }

    public class PedidoNegocio
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public int NegocioId { get; set; }
        public decimal TotalNegocio { get; set; }
        public decimal ComisionPlataforma { get; set; }
        public EstadoPedidoNegocio Estado { get; set; }


        public Pedido Pedido { get; set; }
        public Negocio Negocio { get; set; }
        public ICollection<PedidoItem> PedidoItems { get; set; }
    }
}