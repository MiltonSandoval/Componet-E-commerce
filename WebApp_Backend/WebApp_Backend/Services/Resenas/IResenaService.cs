using WebApp_Backend.DTOs.ResenasDTOs;

namespace WebApp_Backend.Services.Resenas
{
    public interface IResenaService
    {
        Task<ResenaDto> CreateResenaAsync(ResenaCreateDto resenaCreateDto);
        Task<IEnumerable<ResenaDto>> GetResenasPorProductoAsync(int productoId);
        Task<ResenaDto> GetResenaByIdAsync(int id);
    }
}
