using WebApp_Backend.DTOs.PedidosDTOs;
using WebApp_Backend.DTOs.PedidosNegocioDTOs;

namespace WebApp_Backend.Services.Pedidos
{
    public interface IPedidoService
    {
        Task<PedidoCreadoDto> CheckoutAsync(CheckoutDto checkoutDto);
        Task<IEnumerable<PedidoNegocioDto>> GetPedidosPorNegocioAsync(int negocioId);
        Task<bool> UpdatePedidoNegocioEstadoAsync(int pedidoNegocioId, string nuevoEstado);
        Task<IEnumerable<PedidoHistorialDto>> GetPedidosPorUsuarioAsync(int usuarioId);
        Task<PedidoDetalleDto> GetPedidoDetalleAsync(int pedidoId);
    }
}
