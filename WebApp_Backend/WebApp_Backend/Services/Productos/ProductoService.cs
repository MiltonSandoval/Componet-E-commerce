using WebApp_Backend.DTOs.ProductosDTOs;

namespace WebApp_Backend.Services.Productos
{
    public class ProductoService : IProductoService
    {
        private readonly WebAppContext _context;
        private readonly IMapper _mapper;

        public ProductoService(WebAppContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        #region CRUD COMPLETO DE PRODUCTOS
        public async Task<ProductoDto> CreateAsync(ProductoCreateDto productoDto, string imageUrl)
        {
            var producto = _mapper.Map<Producto>(productoDto);
            producto.ImagenUrl = imageUrl;

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            // Para obtener el nombre del negocio y la categoría, necesitamos cargar las entidades relacionadas
            await _context.Entry(producto).Reference(p => p.Negocio).LoadAsync();
            await _context.Entry(producto).Reference(p => p.Categoria).LoadAsync();

            return _mapper.Map<ProductoDto>(producto);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return false;
            }

            producto.EstaActivo = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductoDto>> GetAllAsync()
        {
            var productos = await _context.Productos
                .Include(p => p.Negocio)
                .Include(p => p.Categoria)
                .Where(p => p.Negocio.Estado == EstadoNegocio.Activo && p.Categoria.EstaActiva)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProductoDto>>(productos);
        }

        public async Task<ProductoDto> GetByIdAsync(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Negocio)
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
            {
                return null;
            }

            return _mapper.Map<ProductoDto>(producto);
        }

        public async Task UpdateAsync(int id, ProductoUpdateDto productoDto, string? imageUrl)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                // Opcional: lanzar una excepción si el producto no se encuentra
                return;
            }

            _mapper.Map(productoDto, producto);

            if (!string.IsNullOrEmpty(imageUrl))
            {
                producto.ImagenUrl = imageUrl;
            }

            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region BUSCADOR HÍBRIDO

        public async Task<IEnumerable<ProductoDto>> BuscarProductosAsync(
            string? nombre,
            int? categoriaId,
            string? categoriaNombre,
            int? negocioId,
            string? negocioNombre)
        {
            var query = _context.Productos
                .Include(p => p.Negocio)
                .Include(p => p.Categoria)
                .Where(p => p.EstaActivo && p.Negocio.Estado == EstadoNegocio.Activo && p.Categoria.EstaActiva) // Solo productos activos de negocios activos y categorías activas
                .AsQueryable();

            // 1. Filtrar por nombre de producto (búsqueda parcial)
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                query = query.Where(p => p.Nombre.Contains(nombre));
            }

            // 2. Filtrar por categoría (prioridad: ID, luego nombre)
            if (categoriaId.HasValue)
            {
                query = query.Where(p => p.CategoriaId == categoriaId.Value);
            }
            else if (!string.IsNullOrWhiteSpace(categoriaNombre))
            {
                query = query.Where(p => p.Categoria.Nombre.Contains(categoriaNombre));
            }

            // 3. Filtrar por negocio (prioridad: ID, luego nombre)
            if (negocioId.HasValue)
            {
                query = query.Where(p => p.NegocioId == negocioId.Value);
            }
            else if (!string.IsNullOrWhiteSpace(negocioNombre))
            {
                query = query.Where(p => p.Negocio.Nombre.Contains(negocioNombre));
            }

            var productos = await query.ToListAsync();
            return _mapper.Map<IEnumerable<ProductoDto>>(productos);
        }

        #endregion



        public async Task<IEnumerable<ProductoDto>> GetPorCategoriaAsync(int categoriaId)
        {
            var productos = await _context.Productos
                .Include(p => p.Negocio)
                .Include(p => p.Categoria)
                .Where(p => p.CategoriaId == categoriaId && p.EstaActivo && p.Negocio.Estado == EstadoNegocio.Activo && p.Categoria.EstaActiva)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProductoDto>>(productos);
        }

        public async Task<IEnumerable<ProductoDto>> GetFueraDeStockAsync()
        {
            var productos = await _context.Productos
                .Include(p => p.Negocio)
                .Include(p => p.Categoria)
                .Where(p => p.CantidadStock == 0 && p.EstaActivo)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProductoDto>>(productos);
        }
        public async Task<IEnumerable<ProductoDto>> GetPrincipalesProductosAsync()
        {
            var productos = await _context.Productos
                .Where(p => p.EstaActivo && p.CantidadStock > 0 && p.Negocio.Estado == EstadoNegocio.Activo && p.Categoria.EstaActiva)
                .OrderByDescending(p => p.Id) // Asumiendo que los IDs más altos son los más nuevos
                .Take(8)
                .Include(p => p.Negocio)
                .Include(p => p.Categoria)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProductoDto>>(productos);
        }
    }
}



