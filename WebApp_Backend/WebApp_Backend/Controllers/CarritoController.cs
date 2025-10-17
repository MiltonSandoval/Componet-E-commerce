using Microsoft.AspNetCore.Mvc;
using WebApp_Backend.DTOs.CarritoDTOs;
using WebApp_Backend.Services.Carritos;

namespace WebApp_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarritoController : ControllerBase
    {
        private readonly ICarritoService _carritoService;

        public CarritoController(ICarritoService carritoService)
        {
            _carritoService = carritoService;
        }

        // GET: api/carrito?usuarioId=5
        [HttpGet]
        public async Task<IActionResult> ObtenerCarrito([FromQuery] int? usuarioId)
        {
            try
            {
                var carrito = await _carritoService.ObtenerOCrearCarritoAsync(usuarioId);
                return Ok(carrito);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
            }
        }

        // POST: api/carrito?usuarioId=5
        [HttpPost]
        public async Task<IActionResult> AgregarProducto([FromQuery] int? usuarioId, [FromBody] AgregarProductoDto dto)
        {
            try
            {
                var carrito = await _carritoService.AgregarProductoAsync(usuarioId, dto);
                return Ok(carrito);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
            }
        }

        // PUT: api/carrito?usuarioId=5
        [HttpPut]
        public async Task<IActionResult> ActualizarCantidad([FromQuery] int? usuarioId, [FromBody] ActualizarCantidadDto dto)
        {
            try
            {
                var carrito = await _carritoService.ActualizarCantidadAsync(usuarioId, dto);
                return Ok(carrito);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
            }
        }

        // DELETE: api/carrito/item/5?usuarioId=3
        [HttpDelete("item/{itemId}")]
        public async Task<IActionResult> EliminarItem([FromRoute] int itemId, [FromQuery] int? usuarioId)
        {
            try
            {
                var resultado = await _carritoService.EliminarItemAsync(usuarioId, itemId);
                if (!resultado)
                {
                    return NotFound(new { message = "Item no encontrado" });
                }
                return Ok(new { message = "Item eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
            }
        }

        // DELETE: api/carrito/vaciar?usuarioId=5
        [HttpDelete("vaciar")]
        public async Task<IActionResult> VaciarCarrito([FromQuery] int? usuarioId)
        {
            try
            {
                var resultado = await _carritoService.VaciarCarritoAsync(usuarioId);
                if (!resultado)
                {
                    return NotFound(new { message = "Carrito no encontrado" });
                }
                return Ok(new { message = "Carrito vaciado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
            }
        }

        // GET: api/carrito/abandonados?dias=7
        [HttpGet("abandonados")]
        public async Task<IActionResult> ObtenerAbandonados([FromQuery] int dias = 7)
        {
            try
            {
                var carritos = await _carritoService.ObtenerCarritosAbandonadosAsync(dias);
                return Ok(carritos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
            }
        }
    }
}