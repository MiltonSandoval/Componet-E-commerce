using Microsoft.AspNetCore.Mvc;
using WebApp_Backend.Services.Categorias;
using WebApp_Backend.Services.Negocios;
using WebApp_Backend.Services.Productos;

namespace WebApp_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublicoController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;
        private readonly INegocioService _negocioService;
        private readonly IProductoService _productoService;

        // Inyectaremos más servicios aquí a medida que construyamos más endpoints públicos
        public PublicoController(ICategoriaService categoriaService, INegocioService negocioService, IProductoService productoService)
        {
            _categoriaService = categoriaService;
            _negocioService = negocioService;
            _productoService = productoService;
        }

        [HttpGet("categorias/principales")]
        public async Task<IActionResult> GetPrincipalesCategorias()
        {
            try
            {
                var categorias = await _categoriaService.GetPrincipalesCategoriasAsync();
                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener las categorías principales.", details = ex.Message });
            }
        }

        [HttpGet("negocios/principales")]
        public async Task<IActionResult> GetPrincipalesNegocios()
        {
            try
            {
                var negocios = await _negocioService.GetPrincipalesNegociosAsync();
                return Ok(negocios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener los negocios principales.", details = ex.Message });
            }
        }

        [HttpGet("productos/principales")]
        public async Task<IActionResult> GetPrincipalesProductos()
        {
            try
            {
                var productos = await _productoService.GetPrincipalesProductosAsync();
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener los productos principales.", details = ex.Message });
            }
        }
    }
}
