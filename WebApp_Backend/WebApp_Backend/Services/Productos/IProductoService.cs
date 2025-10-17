using WebApp_Backend.DTOs.ProductosDTOs;

namespace WebApp_Backend.Services.Productos
{
    public interface IProductoService
    {
        Task<IEnumerable<ProductoDto>> GetAllAsync();
        Task<ProductoDto> GetByIdAsync(int id);
        Task<ProductoDto> CreateAsync(ProductoCreateDto productoDto, string imageUrl);
        Task UpdateAsync(int id, ProductoUpdateDto productoDto, string? imageUrl);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ProductoDto>> BuscarProductosAsync(
            string? nombre,
            int? categoriaId,
            string? categoriaNombre,
            int? negocioId,
            string? negocioNombre
        );
        Task<IEnumerable<ProductoDto>> GetPorCategoriaAsync(int categoriaId);
        Task<IEnumerable<ProductoDto>> GetFueraDeStockAsync();
        Task<IEnumerable<ProductoDto>> GetPrincipalesProductosAsync();
    }
}
