using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp_Backend.DTOs.CategoriasDTOs;
using WebApp_Backend.Services.Categorias;

namespace WebApp_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;
        private readonly IWebHostEnvironment _env;

        public CategoriasController(ICategoriaService categoriaService, IWebHostEnvironment env)
        {
            _categoriaService = categoriaService;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategorias()
        {
            var categorias = await _categoriaService.GetAllAsync();
            return Ok(categorias);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateCategoria([FromForm] CategoriaCreateDto categoriaDto)
        {
            if (categoriaDto.Imagen == null || categoriaDto.Imagen.Length == 0)
            {
                return BadRequest("La imagen es requerida.");
            }

            var imageUrl = "";
            try
            {
                var uploadsFolderPath = Path.Combine(_env.WebRootPath, "images", "categorias");
                if (!Directory.Exists(uploadsFolderPath))
                {
                    Directory.CreateDirectory(uploadsFolderPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(categoriaDto.Imagen.FileName);
                var filePath = Path.Combine(uploadsFolderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await categoriaDto.Imagen.CopyToAsync(stream);
                }

                imageUrl = $"/images/categorias/{fileName}";

                var nuevaCategoria = await _categoriaService.CreateAsync(categoriaDto, imageUrl);
                // No hay un endpoint "GetCategoria" aún, así que no podemos usar CreatedAtAction.
                // Devolveremos un Ok con el objeto creado.
                return Ok(nuevaCategoria);
            }
            catch (Exception ex)
            {
                // En caso de error, se podría borrar la imagen si se subió
                if (!string.IsNullOrEmpty(imageUrl))
                {
                    var fullPath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }
                return StatusCode(500, new { message = "Ocurrió un error interno al crear la categoría.", details = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var resultado = await _categoriaService.DeleteAsync(id);
            if (!resultado)
            {
                return NotFound(new { message = "Categoría no encontrada." });
            }
            return NoContent(); // Estándar REST para un DELETE exitoso
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateCategoria(int id, [FromForm] CategoriaUpdateDto categoriaDto)
        {
            string? imageUrl = null;

            // 1. Si se sube una nueva imagen, guardarla
            if (categoriaDto.Imagen != null && categoriaDto.Imagen.Length > 0)
            {
                try
                {
                    var uploadsFolderPath = Path.Combine(_env.WebRootPath, "images", "categorias");
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(categoriaDto.Imagen.FileName);
                    var filePath = Path.Combine(uploadsFolderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await categoriaDto.Imagen.CopyToAsync(stream);
                    }
                    imageUrl = $"/images/categorias/{fileName}";
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "Ocurrió un error al guardar la nueva imagen.", details = ex.Message });
                }
            }

            // 2. Llamar al servicio para actualizar la categoría
            try
            {
                var categoriaActualizada = await _categoriaService.UpdateAsync(id, categoriaDto, imageUrl);
                if (categoriaActualizada == null)
                {
                    return NotFound(new { message = "Categoría no encontrada." });
                }
                return Ok(categoriaActualizada);
            }
            catch (Exception ex)
            {
                // Si la actualización de la BD falla, borrar la imagen que acabamos de subir
                if (!string.IsNullOrEmpty(imageUrl))
                {
                    var fullPath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }
                return StatusCode(500, new { message = "Ocurrió un error interno al actualizar la categoría.", details = ex.Message });
            }
        }
    }
}