namespace WebApp_Backend.DTOs.UsuariosDTOs
{
    public class PerfilDto
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Telefono { get; set; } = null!;
    }
}