namespace WebApp_Backend.DTOs.PedidosItemsDTOs
{
    public class PedidoItemNegocioDto
    {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioCompra { get; set; }
    }
}
