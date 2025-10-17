namespace WebApp_Backend.DTOs.ProductosDTOs
{
    public class ProductoCreateDto
    {
        public int NegocioId { get; set; }
        public int CategoriaId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int CantidadStock { get; set; }
        public IFormFile Imagen { get; set; }
    }
}
