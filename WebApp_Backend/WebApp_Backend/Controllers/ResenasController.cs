using Microsoft.AspNetCore.Mvc;
using WebApp_Backend.DTOs.ResenasDTOs;
using WebApp_Backend.Services.Resenas;

namespace WebApp_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResenasController : ControllerBase
    {
        private readonly IResenaService _resenaService;

        public ResenasController(IResenaService resenaService)
        {
            _resenaService = resenaService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateResena([FromBody] ResenaCreateDto resenaCreateDto)
        {
            try
            {
                var resena = await _resenaService.CreateResenaAsync(resenaCreateDto);
                return CreatedAtAction(nameof(GetResenaById), new { id = resena.Id }, resena); // Asumiendo que tendremos un GetById
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Forbid(ex.Message); // Usamos Forbid (403) si el usuario no compró el producto
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al crear la reseña.", details = ex.Message });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetResenaById(int id)
        {
            var resena = await _resenaService.GetResenaByIdAsync(id);
            if (resena == null)
            {
                return NotFound(new { message = "Reseña no encontrada." });
            }
            return Ok(resena);
        }

        [HttpGet("producto/{productoId}")]
        public async Task<IActionResult> GetResenasPorProducto(int productoId)
        {
            try
            {
                var resenas = await _resenaService.GetResenasPorProductoAsync(productoId);
                return Ok(resenas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener las reseñas.", details = ex.Message });
            }
        }
    }
}
