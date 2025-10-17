using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApp_Backend.DTOs.MetodosPagosDTOs;
using WebApp_Backend.Services.MetodosPagos;

namespace WebApp_Backend.Controllers
{
    [Route("api/clientes/{clienteId}/metodospago")]
    [ApiController]
    [Authorize] // Requiere que el usuario esté autenticado
    public class MetodosPagoController : ControllerBase
    {
        private readonly IMetodoPagoService _metodoPagoService;

        public MetodosPagoController(IMetodoPagoService metodoPagoService)
        {
            _metodoPagoService = metodoPagoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMetodosPago(int clienteId)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (clienteId.ToString() != userIdString && !User.IsInRole("Administrador"))
            {
                return Forbid(); // No es el dueño y no es admin
            }

            var metodosPago = await _metodoPagoService.GetMetodosPagoAsync(clienteId);
            return Ok(metodosPago);
        }

        [HttpGet("{metodoId}", Name = "GetMetodoPagoById")]
        public async Task<IActionResult> GetMetodoPagoById(int clienteId, int metodoId)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (clienteId.ToString() != userIdString && !User.IsInRole("Administrador"))
            {
                return Forbid();
            }
            
            // Placeholder para CreatedAtAction. La lógica real se puede implementar después.
            await Task.CompletedTask;
            return Ok(new { message = $"Obteniendo método de pago {metodoId} para cliente {clienteId}" });
        }

        [HttpPost]
        public async Task<IActionResult> AddMetodoPago(int clienteId, [FromBody] MetodoPagoCreateDto createDto)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (clienteId.ToString() != userIdString && !User.IsInRole("Administrador"))
            {
                return Forbid(); // No es el dueño y no es admin
            }

            try
            {
                var nuevoMetodo = await _metodoPagoService.AddMetodoPagoAsync(clienteId, createDto);
                return CreatedAtAction(nameof(GetMetodoPagoById), new { clienteId = clienteId, metodoId = nuevoMetodo.Id }, nuevoMetodo);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al añadir el método de pago.", details = ex.Message });
            }
        }

        [HttpDelete("{metodoId}")]
        public async Task<IActionResult> DeleteMetodoPago(int clienteId, int metodoId)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (clienteId.ToString() != userIdString && !User.IsInRole("Administrador"))
            {
                return Forbid(); // No es el dueño y no es admin
            }

            var resultado = await _metodoPagoService.DeleteMetodoPagoAsync(clienteId, metodoId);
            if (!resultado)
            {
                return NotFound(new { message = "Método de pago no encontrado o no pertenece al usuario." });
            }

            return NoContent();
        }
    }
}