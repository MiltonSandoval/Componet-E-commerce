using WebApp_Backend.DTOs.CategoriasDTOs;

namespace WebApp_Backend.Services.Categorias
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDto>> GetAllAsync();
        Task<CategoriaDto> CreateAsync(CategoriaCreateDto categoriaDto, string imageUrl);
        Task<CategoriaDto> UpdateAsync(int id, CategoriaUpdateDto categoriaDto, string? newImageUrl);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<CategoriaDto>> GetPrincipalesCategoriasAsync();
    }
}
