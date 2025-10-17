#nullable disable
namespace WebApp_Backend.Models
{
    public class PedidoItem
    {
        public int Id { get; set; }
        public int PedidoNegocioId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioCompra { get; set; }


        public PedidoNegocio PedidoNegocio { get; set; }
        public Producto Producto { get; set; }
    }
}