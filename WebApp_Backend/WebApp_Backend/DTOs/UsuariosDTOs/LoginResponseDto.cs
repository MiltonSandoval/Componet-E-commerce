namespace WebApp_Backend.DTOs.UsuariosDTOs
{
    public class LoginResponseDto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Email { get; set; }
        public List<string> Roles { get; set; } = new List<string>();

    }
}
