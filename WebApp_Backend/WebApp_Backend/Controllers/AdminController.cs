using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApp_Backend.Services.Negocios;
using WebApp_Backend.Services.Usuarios;
using WebApp_Backend.DTOs.UsuariosDTOs;

namespace WebApp_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador")] // Aseguramos todo el controlador para Admins
    public class AdminController : ControllerBase
    {
        private readonly INegocioService _negocioService;
        private readonly IUsuarioService _usuarioService;

        public AdminController(INegocioService negocioService, IUsuarioService usuarioService)
        {
            _negocioService = negocioService;
            _usuarioService = usuarioService;
        }

        // Aquí añadiremos los endpoints de administración

        [HttpGet("usuarios")]
        public async Task<IActionResult> GetAllUsuarios([FromQuery] string? buscar)
        {
            var usuarios = await _usuarioService.GetAllUsuariosAdminAsync(buscar);
            return Ok(usuarios);
        }

        [HttpDelete("negocios/{id}")]
        public async Task<IActionResult> DeleteNegocio(int id)
        {
            var resultado = await _negocioService.DeleteNegocioAdminAsync(id);
            if (!resultado)
            {
                return NotFound(new { message = "Negocio no encontrado." });
            }
            return NoContent();
        }

        [HttpPut("usuarios/{id}")]
        public async Task<IActionResult> UpdateUsuario(int id, [FromBody] AdminUsuarioUpdateDto updateDto)
        {
            try
            {
                var usuarioActualizado = await _usuarioService.UpdateUsuarioAdminAsync(id, updateDto);
                return Ok(usuarioActualizado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al actualizar el usuario.", details = ex.Message });
            }
        }

        [HttpPost("usuarios")]
        public async Task<IActionResult> CreateUsuario([FromBody] AdminUsuarioCreateDto createDto)
        {
            try
            {
                var nuevoUsuario = await _usuarioService.CreateUsuarioAdminAsync(createDto);
                // Idealmente, aquí también se devolvería un CreatedAtAction, 
                // pero necesitaríamos un endpoint para obtener un usuario por ID.
                // Por ahora, un Ok con el objeto creado es suficiente.
                return Ok(nuevoUsuario);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al crear el usuario.", details = ex.Message });
            }
        }

        [HttpGet("negocios")]
        public async Task<IActionResult> GetAllNegocios([FromQuery] string? buscar)
        {
            var negocios = await _negocioService.GetAllNegociosAdminAsync(buscar);
            return Ok(negocios);
        }
    }
}
