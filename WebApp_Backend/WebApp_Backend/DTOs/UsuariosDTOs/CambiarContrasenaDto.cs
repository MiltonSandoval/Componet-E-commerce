namespace WebApp_Backend.DTOs.UsuariosDTOs
{
    public class CambiarContrasenaDto
    {
        public string ContrasenaActual { get; set; } = null!;
        public string NuevaContrasena { get; set; } = null!;
        public string ConfirmarNuevaContrasena { get; set; } = null!;
    }
}