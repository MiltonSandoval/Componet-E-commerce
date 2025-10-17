#nullable disable
namespace WebApp_Backend.Models
{
    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public ICollection<UsuarioRol> UsuarioRoles { get; set; }
    }
}