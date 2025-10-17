#nullable disable
namespace WebApp_Backend.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string ContrasenaHash { get; set; }
        public string GoogleId { get; set; }
        public DateTime FechaCreacion { get; set; }

        public ICollection<UsuarioRol> UsuarioRoles { get; set; }
    }
}