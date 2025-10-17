using WebApp_Backend.DTOs.ResenasDTOs;

namespace WebApp_Backend.Services.Resenas
{
    public class ResenaService : IResenaService
    {
        private readonly WebAppContext _context;
        private readonly IMapper _mapper;

        public ResenaService(WebAppContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ResenaDto> GetResenaByIdAsync(int id)
        {
            var resena = await _context.Resenas
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(r => r.Id == id);

            return _mapper.Map<ResenaDto>(resena); // Devuelve null si no se encuentra
        }

        public async Task<IEnumerable<ResenaDto>> GetResenasPorProductoAsync(int productoId)
        {
            var resenas = await _context.Resenas
                .Where(r => r.ProductoId == productoId)
                .Include(r => r.Usuario)
                .OrderByDescending(r => r.FechaResena)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ResenaDto>>(resenas);
        }

        public async Task<ResenaDto> CreateResenaAsync(ResenaCreateDto resenaCreateDto)
        {
            // Regla de negocio 1: Verificar que el producto y el usuario existen
            var producto = await _context.Productos.FindAsync(resenaCreateDto.ProductoId);
            if (producto == null) throw new ArgumentException("El producto no existe.");

            var usuario = await _context.Usuarios.FindAsync(resenaCreateDto.UsuarioId);
            if (usuario == null) throw new ArgumentException("El usuario no existe.");

            // Regla de negocio 2: Verificar que el usuario ha comprado y recibido el producto
            var haComprado = await _context.Pedidos
                .AnyAsync(p => p.UsuarioId == resenaCreateDto.UsuarioId &&
                               p.PedidoNegocios.Any(pn => pn.PedidoItems.Any(pi => pi.ProductoId == resenaCreateDto.ProductoId)) &&
                               p.EstadoGeneral == EstadoPedido.Recibido); // Solo puede opinar si ya recibió el pedido

            if (!haComprado)
            {
                throw new InvalidOperationException("No puedes dejar una reseña de un producto que no has comprado y recibido.");
            }

            // Regla de negocio 3: Evitar reseñas duplicadas
            var resenaExistente = await _context.Resenas
                .AnyAsync(r => r.UsuarioId == resenaCreateDto.UsuarioId && r.ProductoId == resenaCreateDto.ProductoId);

            if (resenaExistente)
            {
                throw new ArgumentException("Ya has dejado una reseña para este producto.");
            }

            // Crear y guardar la reseña
            var nuevaResena = _mapper.Map<Resena>(resenaCreateDto);
            nuevaResena.FechaResena = DateTime.UtcNow;

            _context.Resenas.Add(nuevaResena);
            await _context.SaveChangesAsync();

            // Cargar el nombre del usuario para el DTO de respuesta
            await _context.Entry(nuevaResena).Reference(r => r.Usuario).LoadAsync();

            return _mapper.Map<ResenaDto>(nuevaResena);
        }
    }
}
