#nullable disable
namespace WebApp_Backend.Models
{
    public enum EstadoNegocio
    {
        Pendiente,
        Activo,
        Rechazado
    }
    public class Negocio
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Nombre { get; set; } = null!;
        public string TelefonoNegocio { get; set; } = null!;
        public string Ubicacion { get; set; } = null!;
        public string Detalles { get; set; }
        public string ImagenPerfilUrl { get; set; }
        public string ImagenBannerUrl { get; set; }
        public EstadoNegocio Estado { get; set; }
        public DateTime FechaCreacion { get; set; }


        public Usuario Usuario { get; set; }
        public ICollection<Trabajador> Trabajadores { get; set; }
        public ICollection<Producto> Productos { get; set; }
    }
}