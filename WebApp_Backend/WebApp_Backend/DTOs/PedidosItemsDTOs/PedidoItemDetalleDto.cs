namespace WebApp_Backend.DTOs.PedidosItemsDTOs
{
    public class PedidoItemDetalleDto
    {
        public string NombreProducto { get; set; }
        public string ImagenUrl { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioCompra { get; set; }
    }
}
