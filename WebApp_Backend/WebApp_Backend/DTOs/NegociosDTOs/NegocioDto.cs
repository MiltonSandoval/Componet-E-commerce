namespace WebApp_Backend.DTOs.NegociosDTOs
{
    public class NegocioDto
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Nombre { get; set; }
        public string TelefonoNegocio { get; set; }
        public string Ubicacion { get; set; }
        public string Detalles { get; set; }
        public string ImagenPerfilUrl { get; set; }
        public string Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
