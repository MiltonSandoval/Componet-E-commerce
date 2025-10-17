using Microsoft.AspNetCore.Http;

namespace WebApp_Backend.DTOs.CategoriasDTOs
{
    public class CategoriaUpdateDto
    {
        public string Nombre { get; set; }
        public IFormFile? Imagen { get; set; } // La imagen es opcional en la actualización
    }
}
