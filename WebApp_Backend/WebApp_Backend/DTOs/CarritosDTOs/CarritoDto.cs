namespace WebApp_Backend.DTOs.CarritosDTOs;
using WebApp_Backend.DTOs.CarritoItemsDTOs;

public class CarritoDto
{
    public int Id { get; set; }
    public int? UsuarioId { get; set; }
    public string Estado { get; set; } = null!;
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaUltimaModificacion { get; set; }
    public List<CarritoItemDto> Items { get; set; } = new List<CarritoItemDto>();
    public decimal Total { get; set; }
}
