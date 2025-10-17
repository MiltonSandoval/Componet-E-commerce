namespace WebApp_Backend.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string ImagenUrl { get; set; } = null!;
        public bool EstaActiva { get; set; } = true;
    }
}