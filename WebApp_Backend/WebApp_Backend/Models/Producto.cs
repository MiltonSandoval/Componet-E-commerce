#nullable disable
namespace WebApp_Backend.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public int NegocioId { get; set; }
        public int CategoriaId { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int CantidadStock { get; set; }
        public string ImagenUrl { get; set; } = null!;
        public bool EstaActivo { get; set; }


        public Negocio Negocio { get; set; }
        public Categoria Categoria { get; set; }
    }

}