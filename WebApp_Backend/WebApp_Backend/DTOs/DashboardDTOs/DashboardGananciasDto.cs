using System.Collections.Generic;

namespace WebApp_Backend.DTOs.DashboardDTOs
{
    public class DashboardGananciasDto
    {
        public List<GananciaPorCategoriaDto> GananciasPorCategoria { get; set; }
        public decimal ComisionTotalPagada { get; set; }
        public decimal GananciaBrutaTotal { get; set; }
        public decimal GananciaNetaTotal => GananciaBrutaTotal - ComisionTotalPagada;
    }
}
