using System.Collections.Generic;
using System.Threading.Tasks;
using WebApp_Backend.DTOs.MetodosPagosDTOs;

namespace WebApp_Backend.Services.MetodosPagos
{
    public interface IMetodoPagoService
    {
        Task<MetodoPagoDto> AddMetodoPagoAsync(int clienteId, MetodoPagoCreateDto createDto);
        Task<IEnumerable<MetodoPagoDto>> GetMetodosPagoAsync(int clienteId);
        Task<bool> DeleteMetodoPagoAsync(int clienteId, int metodoId);
    }
}
