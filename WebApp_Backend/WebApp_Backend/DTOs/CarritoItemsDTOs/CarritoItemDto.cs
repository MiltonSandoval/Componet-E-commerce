namespace WebApp_Backend.DTOs.CarritoItemsDTOs
{
    public class CarritoItemDto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = null!;
        public string ImagenProducto { get; set; } = null!;
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
        public int StockDisponible { get; set; }
        public string NombreNegocio { get; set; } = null!;
    }
}
