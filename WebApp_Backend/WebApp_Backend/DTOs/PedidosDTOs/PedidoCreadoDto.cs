namespace WebApp_Backend.DTOs.PedidosDTOs
{
    public class PedidoCreadoDto
    {
        public int PedidoId { get; set; }
        public string Estado { get; set; }
        public decimal MontoTotal { get; set; }
        public string Mensaje { get; set; }
    }
}
