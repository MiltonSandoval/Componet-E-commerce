namespace WebApp_Backend.DTOs.TrabajadoresDTOs
{
    public class TrabajadorDto
    {
        public int Id { get; set; }
        public int NegocioId { get; set; }
        public int UsuarioId { get; set; }

        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }

        public string NombreNegocio { get; set; }
    }
}