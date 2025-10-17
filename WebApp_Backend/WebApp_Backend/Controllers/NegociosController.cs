using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebApp_Backend.DataAccess;
using WebApp_Backend.DTOs.NegociosDTOs;
using WebApp_Backend.Models;
using WebApp_Backend.Services.Negocios;

namespace WebApp_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NegociosController : ControllerBase
    {
        private readonly INegocioService _negocioService;
        private readonly IWebHostEnvironment _env;
        private readonly WebAppContext _context;

        public NegociosController(INegocioService negocioService, IWebHostEnvironment env, WebAppContext context)
        {
            _negocioService = negocioService;
            _env = env;
            _context = context;
        }

        [HttpPost("{usuarioId}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateNegocio(int usuarioId, [FromForm] NegocioCreateDto negocioDto)
        {
            // 1. Verificar que el usuario existe
            var usuario = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                .FirstOrDefaultAsync(u => u.Id == usuarioId);

            if (usuario == null)
            {
                return NotFound(new { message = "Usuario no encontrado" });
            }

            // 2. Verificar que tiene rol "Cliente"
            var esCliente = usuario.UsuarioRoles.Any(ur => ur.Rol.Nombre == "Cliente");
            if (!esCliente)
            {
                return BadRequest(new { message = "Solo usuarios con rol Cliente pueden registrar negocios" });
            }

            // 3. Verificar que no tenga ya un negocio registrado
            var tieneNegocio = await _context.Negocios.AnyAsync(n => n.UsuarioId == usuarioId);
            if (tieneNegocio)
            {
                return BadRequest(new { message = "Este usuario ya tiene un negocio registrado" });
            }

            // 4. Validar que la imagen sea obligatoria
            if (negocioDto.ImagenPerfil == null || negocioDto.ImagenPerfil.Length == 0)
            {
                return BadRequest(new { message = "La imagen de perfil es requerida" });
            }

            var imageUrl = "";
            try
            {
                // 5. Crear carpeta si no existe
                var uploadsFolderPath = Path.Combine(_env.WebRootPath, "images", "negocios");
                if (!Directory.Exists(uploadsFolderPath))
                {
                    Directory.CreateDirectory(uploadsFolderPath);
                }

                // 6. Guardar imagen con nombre único
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(negocioDto.ImagenPerfil.FileName);
                var filePath = Path.Combine(uploadsFolderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await negocioDto.ImagenPerfil.CopyToAsync(stream);
                }

                imageUrl = $"/images/negocios/{fileName}";


                var nuevoNegocio = await _negocioService.CreateAsync(negocioDto, imageUrl, usuarioId);

                return CreatedAtAction(nameof(GetNegocio), new { id = nuevoNegocio.Id }, nuevoNegocio);
            }
            catch (Exception ex)
            {
                // 8. Limpiar imagen si algo falló
                if (!string.IsNullOrEmpty(imageUrl))
                {
                    var fullPath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }

                return StatusCode(500, new { message = "Error interno al crear el negocio", details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetNegocio(int id)
        {
            var negocio = await _negocioService.GetByIdAsync(id);
            if (negocio == null)
            {
                return NotFound(new { message = "Negocio no encontrado" });
            }
            return Ok(negocio);
        }
        [HttpPost("{id}/rechazar")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> RechazarNegocio(int id)
        {
            var resultado = await _negocioService.RechazarNegocioAsync(id);
            if (!resultado)
            {
                return NotFound(new { message = "No se encontró un negocio pendiente con ese ID." });
            }
            return Ok(new { message = "Negocio rechazado exitosamente." });
        }

        [HttpPost("{id}/aprobar")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> AprobarNegocio(int id)
        {
            var resultado = await _negocioService.AprobarNegocioAsync(id);
            if (!resultado)
            {
                return NotFound(new { message = "No se encontró un negocio pendiente con ese ID." });
            }
            return Ok(new { message = "Negocio aprobado exitosamente." });
        }

        [HttpGet("pendientes")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GetNegociosPendientes()
        {
            var negocios = await _negocioService.GetNegociosPendientesAsync();
            return Ok(negocios);
        }
    }
}