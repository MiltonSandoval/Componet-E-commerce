using System.Threading.Tasks;
using WebApp_Backend.DTOs.DashboardDTOs;

namespace WebApp_Backend.Services.Dashboard
{
    public interface IDashboardService
    {
        Task<DashboardPedidosDto> GetPedidosStatsAsync(int negocioId);
        Task<DashboardProductosDto> GetProductosStatsAsync(int negocioId);
        Task<DashboardGananciasDto> GetGananciasStatsAsync(int negocioId);
    }
}
