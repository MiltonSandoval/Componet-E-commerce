namespace WebApp_Backend.Models
{
    public class Trabajador
    {
        public int Id { get; set; }
        public int NegocioId { get; set; }
        public int UsuarioId { get; set; }


        public Negocio? Negocio { get; set; }
        public Usuario? Usuario { get; set; }
    }
}