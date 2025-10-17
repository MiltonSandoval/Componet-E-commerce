namespace WebApp_Backend.DTOs.TrabajadoresDTOs
{
    public class TrabajadorCreateDto
    {
        public int NegocioId { get; set; }
        public string Email { get; set; } = null!;
    }
}