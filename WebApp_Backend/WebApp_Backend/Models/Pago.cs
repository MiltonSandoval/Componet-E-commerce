#nullable disable
namespace WebApp_Backend.Models
{
    public enum MetodoPagoEnum
    {
        QR,
        Tarjeta
    }

    public enum EstadoPago
    {
        Pendiente,
        Confirmado,
        Rechazado
    }

    public class Pago
    {
        public int Id { get; set; }
        public int CarritoId { get; set; }
        public int UsuarioId { get; set; }
        public MetodoPagoEnum MetodoPago { get; set; }
        public EstadoPago EstadoPago { get; set; }
        public DateTime FechaPago { get; set; }


        public Carrito Carrito { get; set; }
        public Usuario Usuario { get; set; }
    }

}