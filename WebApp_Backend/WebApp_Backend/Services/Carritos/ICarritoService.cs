using WebApp_Backend.DTOs.CarritoDTOs;
using WebApp_Backend.DTOs.CarritosDTOs;

namespace WebApp_Backend.Services.Carritos
{
    public interface ICarritoService
    {
        Task<CarritoDto> ObtenerOCrearCarritoAsync(int? usuarioId);
        Task<CarritoDto> AgregarProductoAsync(int? usuarioId, AgregarProductoDto dto);
        Task<CarritoDto> ActualizarCantidadAsync(int? usuarioId, ActualizarCantidadDto dto);
        Task<bool> EliminarItemAsync(int? usuarioId, int itemId);
        Task<bool> VaciarCarritoAsync(int? usuarioId);
        Task<IEnumerable<CarritoDto>> ObtenerCarritosAbandonadosAsync(int diasInactividad);
    }
}