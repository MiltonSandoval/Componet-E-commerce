namespace WebApp_Backend.DTOs.MetodosPagosDTOs
{
    public class MetodoPagoDto
    {
        public int Id { get; set; }
        public string TipoTarjeta { get; set; } // Visa, MasterCard, etc.
        public string NumeroTarjetaEnmascarado { get; set; }
        public int MesExpiracion { get; set; }
        public int AnoExpiracion { get; set; }
        public string NombreTitular { get; set; }
    }
}
