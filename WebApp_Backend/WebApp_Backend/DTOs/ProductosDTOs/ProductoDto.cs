namespace WebApp_Backend.DTOs.ProductosDTOs
{
    public class ProductoDto
    {
        public int Id { get; set; }
        public int NegocioId { get; set; }
        public string NombreNegocio { get; set; }
        public int CategoriaId { get; set; }
        public string NombreCategoria { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int CantidadStock { get; set; }
        public string ImagenUrl { get; set; }
        public bool EstaActivo { get; set; }
    }
}
