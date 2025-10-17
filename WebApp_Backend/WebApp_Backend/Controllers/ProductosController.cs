using Microsoft.AspNetCore.Mvc;
using WebApp_Backend.DTOs.ProductosDTOs;
using WebApp_Backend.Services.Productos;

namespace WebApp_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _productoService;
        private readonly IWebHostEnvironment _env;

        public ProductosController(IProductoService productoService, IWebHostEnvironment env)
        {
            _productoService = productoService;
            _env = env;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProducto(int id)
        {
            var producto = await _productoService.GetByIdAsync(id);
            if (producto == null)
            {
                return NotFound();
            }
            return Ok(producto);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateProducto([FromForm] ProductoCreateDto productoDto)
        {
            if (productoDto.Imagen == null || productoDto.Imagen.Length == 0)
            {
                return BadRequest("La imagen es requerida.");
            }

            var imageUrl = "";
            try
            {
                var uploadsFolderPath = Path.Combine(_env.WebRootPath, "images", "productos");
                if (!Directory.Exists(uploadsFolderPath))
                {
                    Directory.CreateDirectory(uploadsFolderPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(productoDto.Imagen.FileName);
                var filePath = Path.Combine(uploadsFolderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await productoDto.Imagen.CopyToAsync(stream);
                }

                imageUrl = $"/images/productos/{fileName}";

                var nuevoProducto = await _productoService.CreateAsync(productoDto, imageUrl);
                return CreatedAtAction(nameof(GetProducto), new { id = nuevoProducto.Id }, nuevoProducto);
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
                return StatusCode(500, new { message = "Ocurrió un error interno al crear el producto.", details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateProducto(int id, [FromForm] ProductoUpdateDto productoDto)
        {
            string? imageUrl = null;
            if (productoDto.Imagen != null && productoDto.Imagen.Length > 0)
            {
                try
                {
                    var uploadsFolderPath = Path.Combine(_env.WebRootPath, "images", "productos");
                    if (!Directory.Exists(uploadsFolderPath))
                    {
                        Directory.CreateDirectory(uploadsFolderPath);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(productoDto.Imagen.FileName);
                    var filePath = Path.Combine(uploadsFolderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await productoDto.Imagen.CopyToAsync(stream);
                    }

                    imageUrl = $"/images/productos/{fileName}";

                    // Opcional: Lógica para borrar la imagen antigua
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "Ocurrió un error al actualizar la imagen.", details = ex.Message });
                }
            }

            try
            {
                await _productoService.UpdateAsync(id, productoDto, imageUrl);
                return NoContent();
            }
            catch (Exception ex)
            {
                // En caso de error, se podría borrar la nueva imagen si se subió
                if (!string.IsNullOrEmpty(imageUrl))
                {
                    var fullPath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }
                return StatusCode(500, new { message = "Ocurrió un error interno al actualizar el producto.", details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var result = await _productoService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        // BUSCADOR HÍBRIDO DE PRODUCTOS
        [HttpGet]
        public async Task<IActionResult> BuscarProductos(
            [FromQuery] string? nombre,
            [FromQuery] int? categoriaId,
            [FromQuery] string? categoria,
            [FromQuery] int? negocioId,
            [FromQuery] string? negocio)
        {
            // Si no hay filtros, devuelve todos
            if (string.IsNullOrWhiteSpace(nombre) &&
                !categoriaId.HasValue &&
                string.IsNullOrWhiteSpace(categoria) &&
                !negocioId.HasValue &&
                string.IsNullOrWhiteSpace(negocio))
            {
                var todosProductos = await _productoService.GetAllAsync();
                return Ok(todosProductos);
            }
            var productos = await _productoService.BuscarProductosAsync(
                nombre,
                categoriaId,
                categoria,
                negocioId,
                negocio
            );

            return Ok(productos);
        }
        // PRODUCTOS POR CATEGORÍA
        [HttpGet("categoria/{categoriaId}")]
        public async Task<IActionResult> GetPorCategoria(int categoriaId)
        {
            if (categoriaId <= 0)
            {
                return BadRequest(new { message = "ID de categoría inválido" });
            }

            var productos = await _productoService.GetPorCategoriaAsync(categoriaId);
            return Ok(productos);
        }

        // PRODUCTOS FUERA DE STOCK
        [HttpGet("fuera-stock")]
        public async Task<IActionResult> GetFueraDeStock()
        {
            var productos = await _productoService.GetFueraDeStockAsync();
            return Ok(productos);
        }
    }
}