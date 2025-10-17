using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApp_Backend.DTOs.UsuariosDTOs
{
    public class AdminUsuarioCreateDto
    {
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Apellido { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string? Telefono { get; set; }
        [Required]
        public string Password { get; set; }
        
        // Lista de nombres de roles, ej: ["Cliente", "Emprendedor"]
        [Required]
        public List<string> Roles { get; set; }
    }
}
