using Microsoft.AspNetCore.Mvc;
using WebApp_Backend.DTOs.TrabajadoresDTOs;
using WebApp_Backend.Services.Trabajadores;

namespace WebApp_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrabajadoresController : ControllerBase
    {
        private readonly ITrabajadorService _trabajadorService;

        public TrabajadoresController(ITrabajadorService trabajadorService)
        {
            _trabajadorService = trabajadorService;
        }

        // CREATE - Agregar trabajador por email
        [HttpPost("{emprendedorId}")]
        public async Task<IActionResult> Create(int emprendedorId, [FromBody] TrabajadorCreateDto dto)
        {
            try
            {
                var trabajador = await _trabajadorService.CreateAsync(dto, emprendedorId);
                return CreatedAtAction(nameof(GetById), new { id = trabajador.Id }, trabajador);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
            }
        }

        // READ - Obtener todos los trabajadores de un negocio
        [HttpGet("negocio/{negocioId}")]
        public async Task<IActionResult> GetByNegocio(int negocioId)
        {
            var trabajadores = await _trabajadorService.GetAllByNegocioAsync(negocioId);
            return Ok(trabajadores);
        }

        // READ - Obtener trabajador por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var trabajador = await _trabajadorService.GetByIdAsync(id);
            if (trabajador == null)
            {
                return NotFound(new { message = "Trabajador no encontrado" });
            }
            return Ok(trabajador);
        }

        // DELETE - Eliminar trabajador
        [HttpDelete("{id}/emprendedor/{emprendedorId}")]
        public async Task<IActionResult> Delete(int id, int emprendedorId)
        {
            try
            {
                var resultado = await _trabajadorService.DeleteAsync(id, emprendedorId);
                if (!resultado)
                {
                    return NotFound(new { message = "Trabajador no encontrado" });
                }
                return Ok(new { message = "Trabajador eliminado exitosamente" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
            }
        }
    }
}