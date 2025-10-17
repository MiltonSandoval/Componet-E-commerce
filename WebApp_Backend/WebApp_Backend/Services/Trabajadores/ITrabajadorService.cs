using WebApp_Backend.DTOs.TrabajadoresDTOs;

namespace WebApp_Backend.Services.Trabajadores
{
    public interface ITrabajadorService
    {
        Task<TrabajadorDto> CreateAsync(TrabajadorCreateDto dto, int emprendedorId);
        Task<IEnumerable<TrabajadorDto>> GetAllByNegocioAsync(int negocioId);
        Task<TrabajadorDto> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id, int emprendedorId);
        Task<bool> VerificarEsDuenoNegocioAsync(int usuarioId, int negocioId);
    }
}