namespace WebApp_Backend.DTOs.ResenasDTOs
{
    public class ResenaCreateDto
    {
        public int ProductoId { get; set; }
        public int UsuarioId { get; set; } // The ID of the user writing the review
        public int Calificacion { get; set; }
        public string Comentario { get; set; }
    }
}
