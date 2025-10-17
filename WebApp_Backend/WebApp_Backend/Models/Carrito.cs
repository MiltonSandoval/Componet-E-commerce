#nullable disable
namespace WebApp_Backend.Models
{
    public enum EstadoCarrito
    {
        Activo,
        Abandonado,
        Pagado
    }

    public class Carrito
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public EstadoCarrito Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaUltimaModificacion { get; set; }


        public Usuario Usuario { get; set; }
        public ICollection<CarritoItem> CarritoItems { get; set; }
    }
}