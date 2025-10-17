namespace WebApp_Backend.DTOs.NegociosDTOs
{
    public class NegocioCreateDto
    {
        public string Nombre { get; set; }
        public string TelefonoNegocio { get; set; }
        public string Ubicacion { get; set; }
        public string Detalles { get; set; }
        public IFormFile ImagenPerfil { get; set; }
    }
}
