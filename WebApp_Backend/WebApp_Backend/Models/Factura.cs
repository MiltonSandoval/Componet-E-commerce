namespace WebApp_Backend.Models
{
    public class Factura
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public string NumeroFactura { get; set; } = null!;
        public string NombreFacturacion { get; set; } = null!;
        public string? CiNitFacturacion { get; set; }
        public string? EmailFacturacion { get; set; }
        public string? TelefonoFacturacion { get; set; }
        public DateTime FechaEmision { get; set; }


        public Pedido? Pedido { get; set; }
    }
}