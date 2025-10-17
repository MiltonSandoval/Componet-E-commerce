using WebApp_Backend.DTOs.CarritoDTOs;
using WebApp_Backend.DTOs.CarritoItemsDTOs;
using WebApp_Backend.DTOs.CarritosDTOs;

namespace WebApp_Backend.Services.Carritos
{
    public class CarritoService : ICarritoService
    {
        private readonly WebAppContext _context;
        private readonly IMapper _mapper;

        public CarritoService(WebAppContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CarritoDto> ObtenerOCrearCarritoAsync(int? usuarioId)
        {
            var carrito = await _context.Carritos
                .Include(c => c.CarritoItems)
                .ThenInclude(i => i.Producto)
                .ThenInclude(p => p.Negocio)
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Estado == EstadoCarrito.Activo);

            if (carrito == null)
            {
                carrito = new Carrito
                {
                    UsuarioId = usuarioId,
                    Estado = EstadoCarrito.Activo,
                    FechaCreacion = DateTime.Now,
                    FechaUltimaModificacion = DateTime.Now
                };

                await _context.Carritos.AddAsync(carrito);
                await _context.SaveChangesAsync();
            }

            return MapearCarritoDto(carrito);
        }

        public async Task<CarritoDto> AgregarProductoAsync(int? usuarioId, AgregarProductoDto dto)
        {
            // Verificar que el producto existe y está activo
            var producto = await _context.Productos
                .Include(p => p.Negocio)
                .FirstOrDefaultAsync(p => p.Id == dto.ProductoId);

            if (producto == null)
            {
                throw new ArgumentException("Producto no encontrado");
            }

            if (!producto.EstaActivo || producto.Negocio.Estado != EstadoNegocio.Activo)
            {
                throw new InvalidOperationException("El producto no está disponible");
            }

            if (producto.CantidadStock < dto.Cantidad)
            {
                throw new InvalidOperationException($"Stock insuficiente. Disponible: {producto.CantidadStock}");
            }

            // Obtener o crear carrito
            var carrito = await _context.Carritos
                .Include(c => c.CarritoItems)
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Estado == EstadoCarrito.Activo);

            if (carrito == null)
            {
                carrito = new Carrito
                {
                    UsuarioId = usuarioId,
                    Estado = EstadoCarrito.Activo,
                    FechaCreacion = DateTime.Now,
                    FechaUltimaModificacion = DateTime.Now
                };
                await _context.Carritos.AddAsync(carrito);
                await _context.SaveChangesAsync();
            }

            // Verificar si el producto ya está en el carrito
            var itemExistente = carrito.CarritoItems.FirstOrDefault(i => i.ProductoId == dto.ProductoId);

            if (itemExistente != null)
            {
                // Actualizar cantidad
                var nuevaCantidad = itemExistente.Cantidad + dto.Cantidad;

                if (nuevaCantidad > producto.CantidadStock)
                {
                    throw new InvalidOperationException($"Stock insuficiente. Disponible: {producto.CantidadStock}");
                }

                itemExistente.Cantidad = nuevaCantidad;
            }
            else
            {
                // Agregar nuevo item
                var nuevoItem = new CarritoItem
                {
                    CarritoId = carrito.Id,
                    ProductoId = dto.ProductoId,
                    Cantidad = dto.Cantidad
                };
                await _context.CarritoItems.AddAsync(nuevoItem);
            }

            carrito.FechaUltimaModificacion = DateTime.Now;
            await _context.SaveChangesAsync();

            // Recargar con includes
            carrito = await _context.Carritos
                .Include(c => c.CarritoItems)
                .ThenInclude(i => i.Producto)
                .ThenInclude(p => p.Negocio)
                .FirstOrDefaultAsync(c => c.Id == carrito.Id);

            return MapearCarritoDto(carrito);
        }

        public async Task<CarritoDto> ActualizarCantidadAsync(int? usuarioId, ActualizarCantidadDto dto)
        {
            var carrito = await _context.Carritos
                .Include(c => c.CarritoItems)
                .ThenInclude(i => i.Producto)
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Estado == EstadoCarrito.Activo);

            if (carrito == null)
            {
                throw new ArgumentException("Carrito no encontrado");
            }

            var item = carrito.CarritoItems.FirstOrDefault(i => i.Id == dto.CarritoItemId);
            if (item == null)
            {
                throw new ArgumentException("Item no encontrado en el carrito");
            }

            if (dto.Cantidad > item.Producto.CantidadStock)
            {
                throw new InvalidOperationException($"Stock insuficiente. Disponible: {item.Producto.CantidadStock}");
            }

            item.Cantidad = dto.Cantidad;
            carrito.FechaUltimaModificacion = DateTime.Now;
            await _context.SaveChangesAsync();

            // Recargar con includes
            carrito = await _context.Carritos
                .Include(c => c.CarritoItems)
                .ThenInclude(i => i.Producto)
                .ThenInclude(p => p.Negocio)
                .FirstOrDefaultAsync(c => c.Id == carrito.Id);

            return MapearCarritoDto(carrito);
        }

        public async Task<bool> EliminarItemAsync(int? usuarioId, int itemId)
        {
            var carrito = await _context.Carritos
                .Include(c => c.CarritoItems)
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Estado == EstadoCarrito.Activo);

            if (carrito == null)
            {
                return false;
            }

            var item = carrito.CarritoItems.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
            {
                return false;
            }

            _context.CarritoItems.Remove(item);
            carrito.FechaUltimaModificacion = DateTime.Now;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> VaciarCarritoAsync(int? usuarioId)
        {
            var carrito = await _context.Carritos
                .Include(c => c.CarritoItems)
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Estado == EstadoCarrito.Activo);

            if (carrito == null)
            {
                return false;
            }

            _context.CarritoItems.RemoveRange(carrito.CarritoItems);
            carrito.FechaUltimaModificacion = DateTime.Now;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<CarritoDto>> ObtenerCarritosAbandonadosAsync(int diasInactividad)
        {
            var fechaLimite = DateTime.Now.AddDays(-diasInactividad);

            var carritos = await _context.Carritos
                .Include(c => c.CarritoItems)
                .ThenInclude(i => i.Producto)
                .ThenInclude(p => p.Negocio)
                .Where(c => c.Estado == EstadoCarrito.Activo &&
                           c.FechaUltimaModificacion < fechaLimite &&
                           c.CarritoItems.Any())
                .ToListAsync();

            return carritos.Select(c => MapearCarritoDto(c));
        }

        private CarritoDto MapearCarritoDto(Carrito carrito)
        {
            var items = carrito.CarritoItems?.Select(i => new CarritoItemDto
            {
                Id = i.Id,
                ProductoId = i.ProductoId,
                NombreProducto = i.Producto.Nombre,
                ImagenProducto = i.Producto.ImagenUrl,
                PrecioUnitario = i.Producto.Precio,
                Cantidad = i.Cantidad,
                Subtotal = i.Producto.Precio * i.Cantidad,
                StockDisponible = i.Producto.CantidadStock,
                NombreNegocio = i.Producto.Negocio.Nombre
            }).ToList() ?? new List<CarritoItemDto>();

            return new CarritoDto
            {
                Id = carrito.Id,
                UsuarioId = carrito.UsuarioId,
                Estado = carrito.Estado.ToString(),
                FechaCreacion = carrito.FechaCreacion,
                FechaUltimaModificacion = carrito.FechaUltimaModificacion,
                Items = items,
                Total = items.Sum(i => i.Subtotal)
            };
        }
    }
}