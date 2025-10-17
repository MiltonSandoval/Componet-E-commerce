namespace WebApp_Backend.DTOs.ResenasDTOs
{
    public class ResenaDto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string NombreUsuario { get; set; }
        public int Calificacion { get; set; }
        public string Comentario { get; set; }
        public DateTime FechaResena { get; set; }
    }
}
