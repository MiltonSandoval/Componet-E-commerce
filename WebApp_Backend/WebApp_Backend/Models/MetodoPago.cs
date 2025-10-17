namespace WebApp_Backend.Models
{
    public class MetodoPago
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string NumeroTarjeta { get; set; } = null!;
        public int MesExpiracion { get; set; }
        public int AnoExpiracion { get; set; }
        public string NombreTitular { get; set; } = null!;
        public string? CodigoPostal { get; set; }


        public Usuario? Usuario { get; set; }
    }
}