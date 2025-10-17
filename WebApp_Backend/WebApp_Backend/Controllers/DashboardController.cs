using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApp_Backend.DataAccess;
using WebApp_Backend.Services.Dashboard;

namespace WebApp_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Emprendedor,Administrador")] // Solo Emprendedores y Admins pueden ver el dashboard
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly WebAppContext _context; // Necesario para el chequeo de seguridad

        public DashboardController(IDashboardService dashboardService, WebAppContext context)
        {
            _dashboardService = dashboardService;
            _context = context;
        }

        // Endpoints del dashboard se añadirán aquí

        [HttpGet("negocio/{negocioId}/ganancias")]
        public async Task<IActionResult> GetGananciasStats(int negocioId)
        {
            // --- INICIO DE CHEQUEO DE SEGURIDAD ---
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized();
            }

            if (!User.IsInRole("Administrador"))
            {
                var esDueño = await _context.Negocios
                    .AnyAsync(n => n.Id == negocioId && n.UsuarioId == int.Parse(userIdString));
                
                if (!esDueño)
                {
                    return Forbid();
                }
            }
            // --- FIN DE CHEQUEO DE SEGURIDAD ---

            try
            {
                var stats = await _dashboardService.GetGananciasStatsAsync(negocioId);
                return Ok(stats);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener las estadísticas de ganancias.", details = ex.Message });
            }
        }

        [HttpGet("negocio/{negocioId}/productos")]
        public async Task<IActionResult> GetProductosStats(int negocioId)
        {
            // --- INICIO DE CHEQUEO DE SEGURIDAD ---
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized();
            }

            if (!User.IsInRole("Administrador"))
            {
                var esDueño = await _context.Negocios
                    .AnyAsync(n => n.Id == negocioId && n.UsuarioId == int.Parse(userIdString));
                
                if (!esDueño)
                {
                    return Forbid();
                }
            }
            // --- FIN DE CHEQUEO DE SEGURIDAD ---

            try
            {
                var stats = await _dashboardService.GetProductosStatsAsync(negocioId);
                return Ok(stats);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener las estadísticas de productos.", details = ex.Message });
            }
        }

        [HttpGet("negocio/{negocioId}/pedidos")]
        public async Task<IActionResult> GetPedidosStats(int negocioId)
        {
            // --- INICIO DE CHEQUEO DE SEGURIDAD ---
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(); // No debería pasar si [Authorize] funciona
            }

            if (!User.IsInRole("Administrador")) // Si no es admin, verificar que es el dueño
            {
                var esDueño = await _context.Negocios
                    .AnyAsync(n => n.Id == negocioId && n.UsuarioId == int.Parse(userIdString));
                
                if (!esDueño)
                {
                    // El usuario no es admin y no es el dueño del negocio que solicita
                    return Forbid(); 
                }
            }
            // --- FIN DE CHEQUEO DE SEGURIDAD ---

            try
            {
                var stats = await _dashboardService.GetPedidosStatsAsync(negocioId);
                return Ok(stats);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener las estadísticas de pedidos.", details = ex.Message });
            }
        }
    }
}
