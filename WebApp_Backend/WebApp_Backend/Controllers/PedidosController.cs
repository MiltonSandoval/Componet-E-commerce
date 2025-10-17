using Microsoft.AspNetCore.Mvc;
using WebApp_Backend.DTOs.PedidosDTOs;
using WebApp_Backend.DTOs.PedidosNegocioDTOs;
using WebApp_Backend.Services.Pedidos;

namespace WebApp_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidosController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpGet("{pedidoId}")]
        public async Task<IActionResult> GetPedidoDetalle(int pedidoId)
        {
            try
            {
                var pedido = await _pedidoService.GetPedidoDetalleAsync(pedidoId);
                if (pedido == null)
                {
                    return NotFound(new { message = "Pedido no encontrado." });
                }
                return Ok(pedido);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener el detalle del pedido.", details = ex.Message });
            }
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> GetPedidosPorUsuario(int usuarioId)
        {
            try
            {
                var historial = await _pedidoService.GetPedidosPorUsuarioAsync(usuarioId);
                return Ok(historial);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener el historial de pedidos.", details = ex.Message });
            }
        }

        [HttpPut("negocio/{pedidoNegocioId}/estado")]
        public async Task<IActionResult> UpdatePedidoNegocioEstado(int pedidoNegocioId, [FromBody] UpdatePedidoNegocioEstadoDto dto)
        {
            try
            {
                var resultado = await _pedidoService.UpdatePedidoNegocioEstadoAsync(pedidoNegocioId, dto.NuevoEstado);
                if (!resultado)
                {
                    return NotFound(new { message = "El pedido del negocio no fue encontrado." });
                }
                return Ok(new { message = "Estado del pedido actualizado exitosamente." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al actualizar el estado del pedido.", details = ex.Message });
            }
        }

        [HttpGet("negocio/{negocioId}")]
        public async Task<IActionResult> GetPedidosPorNegocio(int negocioId)
        {
            try
            {
                var pedidos = await _pedidoService.GetPedidosPorNegocioAsync(negocioId);
                return Ok(pedidos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener los pedidos.", details = ex.Message });
            }
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutDto checkoutDto)
        {
            try
            {
                var resultado = await _pedidoService.CheckoutAsync(checkoutDto);
                return Ok(resultado);
            }
            catch (ArgumentException ex) // Errores de validación de negocio
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex) // Recurso no encontrado (ej. carrito)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al procesar el pedido.", details = ex.Message });
            }
        }
    }
}
