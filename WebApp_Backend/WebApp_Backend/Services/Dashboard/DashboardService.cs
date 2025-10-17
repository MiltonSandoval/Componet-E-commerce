using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebApp_Backend.DataAccess;
using WebApp_Backend.DTOs.DashboardDTOs;
using WebApp_Backend.Models;

namespace WebApp_Backend.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly WebAppContext _context;

        public DashboardService(WebAppContext context)
        {
            _context = context;
        }

        public async Task<DashboardGananciasDto> GetGananciasStatsAsync(int negocioId)
        {
            var pedidosEntregados = await _context.PedidoNegocios
                .Where(pn => pn.NegocioId == negocioId && pn.Estado == EstadoPedidoNegocio.Entregado)
                .Include(pn => pn.PedidoItems)
                .ThenInclude(pi => pi.Producto)
                .ThenInclude(p => p.Categoria)
                .ToListAsync();

            if (!pedidosEntregados.Any())
            {
                return new DashboardGananciasDto
                {
                    GananciasPorCategoria = new List<GananciaPorCategoriaDto>(),
                    ComisionTotalPagada = 0,
                    GananciaBrutaTotal = 0
                };
            }

            var comisionTotal = pedidosEntregados.Sum(pn => pn.ComisionPlataforma);
            var gananciaBrutaTotal = pedidosEntregados.Sum(pn => pn.TotalNegocio);

            var gananciasPorCategoria = pedidosEntregados
                .SelectMany(pn => pn.PedidoItems)
                .GroupBy(pi => pi.Producto.Categoria.Nombre)
                .Select(g => new GananciaPorCategoriaDto
                {
                    Categoria = g.Key,
                    GananciaBruta = g.Sum(pi => pi.PrecioCompra * pi.Cantidad)
                })
                .OrderBy(dto => dto.Categoria)
                .ToList();

            return new DashboardGananciasDto
            {
                GananciasPorCategoria = gananciasPorCategoria,
                ComisionTotalPagada = comisionTotal,
                GananciaBrutaTotal = gananciaBrutaTotal
            };
        }

        public async Task<DashboardProductosDto> GetProductosStatsAsync(int negocioId)
        {
            var productos = await _context.Productos
                .Where(p => p.NegocioId == negocioId && p.EstaActivo)
                .Include(p => p.Categoria)
                .ToListAsync();

            var productosPorCategoria = productos
                .GroupBy(p => p.Categoria.Nombre)
                .Select(g => new ProductoPorCategoriaDto
                {
                    Categoria = g.Key,
                    Cantidad = g.Count()
                })
                .OrderBy(dto => dto.Categoria)
                .ToList();

            var totalEnStock = productos.Sum(p => p.CantidadStock);

            return new DashboardProductosDto
            {
                ProductosPorCategoria = productosPorCategoria,
                TotalProductosEnStock = totalEnStock
            };
        }

        public async Task<DashboardPedidosDto> GetPedidosStatsAsync(int negocioId)
        {
            // Opcional: Verificar que el negocio existe, aunque la consulta devolverá 0 si no hay pedidos.
            var negocioExiste = await _context.Negocios.AnyAsync(n => n.Id == negocioId);
            if (!negocioExiste)
            {
                throw new ArgumentException("El negocio especificado no existe.");
            }

            var stats = await _context.PedidoNegocios
                .Where(pn => pn.NegocioId == negocioId)
                .GroupBy(pn => pn.Estado)
                .Select(g => new { Estado = g.Key, Cantidad = g.Count() })
                .ToListAsync();

            var dto = new DashboardPedidosDto();
            foreach (var stat in stats)
            {
                switch (stat.Estado)
                {
                    case EstadoPedidoNegocio.Pendiente:
                        dto.Pendientes = stat.Cantidad;
                        break;
                    case EstadoPedidoNegocio.Confirmado:
                        dto.Confirmados = stat.Cantidad;
                        break;
                    case EstadoPedidoNegocio.Enviado:
                        dto.Enviados = stat.Cantidad;
                        break;
                    case EstadoPedidoNegocio.Entregado:
                        dto.Entregados = stat.Cantidad;
                        break;
                    case EstadoPedidoNegocio.Rechazado:
                        dto.Rechazados = stat.Cantidad;
                        break;
                }
            }
            return dto;
        }
    }
}
