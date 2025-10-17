using System.ComponentModel.DataAnnotations;

namespace WebApp_Backend.DTOs.MetodosPagosDTOs
{
    public class MetodoPagoCreateDto
    {
        [Required]
        [CreditCard]
        public string NumeroTarjeta { get; set; }

        [Required]
        [Range(1, 12)]
        public int MesExpiracion { get; set; }

        [Required]
        public int AnoExpiracion { get; set; }

        [Required]
        public string NombreTitular { get; set; }

        public string? CodigoPostal { get; set; }
    }
}
