using WebApp_Backend.DTOs.NegociosDTOs;

namespace WebApp_Backend.Services.Negocios
{
    public interface INegocioService
    {
        Task<NegocioDto> CreateAsync(NegocioCreateDto negocioDto, string imageUrl, int usuarioId);
        Task<NegocioDto> GetByIdAsync(int id);
        Task<IEnumerable<NegocioDto>> GetNegociosPendientesAsync();
        Task<bool> AprobarNegocioAsync(int negocioId);
        Task<bool> RechazarNegocioAsync(int negocioId);
        Task<IEnumerable<NegocioDto>> GetAllNegociosAdminAsync(string? searchTerm);
        Task<bool> DeleteNegocioAdminAsync(int negocioId);
        Task<IEnumerable<NegocioDto>> GetPrincipalesNegociosAsync();
    }
}
