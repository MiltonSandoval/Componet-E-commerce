using System.Collections.Generic;

namespace WebApp_Backend.DTOs.DashboardDTOs
{
    public class DashboardProductosDto
    {
        public List<ProductoPorCategoriaDto> ProductosPorCategoria { get; set; }
        public int TotalProductosEnStock { get; set; }
    }
}
