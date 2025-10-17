#nullable disable
namespace WebApp_Backend.Models
{
    public class Resena
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int UsuarioId { get; set; }
        public int Calificacion { get; set; }
        public string Comentario { get; set; }
        public DateTime FechaResena { get; set; }


        public Producto Producto { get; set; }
        public Usuario Usuario { get; set; }
    }
}