using WebApp_Backend.DTOs.NegociosDTOs;

namespace WebApp_Backend.Services.Negocios
{
    public class NegocioService : INegocioService
    {
        private readonly WebAppContext _context;
        private readonly IMapper _mapper;

        public NegocioService(WebAppContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<NegocioDto> CreateAsync(NegocioCreateDto negocioDto, string imageUrl, int usuarioId)
        {
            var negocio = _mapper.Map<Negocio>(negocioDto);
            negocio.ImagenPerfilUrl = imageUrl;
            negocio.UsuarioId = usuarioId;
            negocio.Estado = EstadoNegocio.Pendiente; // Estado inicial

            _context.Negocios.Add(negocio);
            await _context.SaveChangesAsync();

            return _mapper.Map<NegocioDto>(negocio);
        }

        public async Task<NegocioDto> GetByIdAsync(int id)
        {
            var negocio = await _context.Negocios.FirstOrDefaultAsync(n => n.Id == id);
            return _mapper.Map<NegocioDto>(negocio);
        }
        public async Task<IEnumerable<NegocioDto>> GetNegociosPendientesAsync()
        {
            var negocios = await _context.Negocios
                .Include(n => n.Usuario)
                .Where(n => n.Estado == EstadoNegocio.Pendiente)
                .ToListAsync();

            return _mapper.Map<IEnumerable<NegocioDto>>(negocios);
        }

        public async Task<bool> DeleteNegocioAdminAsync(int negocioId)
        {
            var negocio = await _context.Negocios.FindAsync(negocioId);
            if (negocio == null)
            {
                return false;
            }

            // Usamos el estado 'Rechazado' como una forma de borrado lógico
            negocio.Estado = EstadoNegocio.Rechazado;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<NegocioDto>> GetAllNegociosAdminAsync(string? searchTerm)
        {
            var query = _context.Negocios.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(n => n.Nombre.Contains(searchTerm));
            }

            var negocios = await query.OrderBy(n => n.Nombre).ToListAsync();
            return _mapper.Map<IEnumerable<NegocioDto>>(negocios);
        }

        public async Task<bool> RechazarNegocioAsync(int negocioId)
        {
            var negocio = await _context.Negocios.FindAsync(negocioId);
            if (negocio == null || negocio.Estado != EstadoNegocio.Pendiente)
            {
                return false;
            }

            negocio.Estado = EstadoNegocio.Rechazado;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AprobarNegocioAsync(int negocioId)
        {
            var negocio = await _context.Negocios.FindAsync(negocioId);
            if (negocio == null || negocio.Estado != EstadoNegocio.Pendiente)
            {
                return false;
            }

            negocio.Estado = EstadoNegocio.Activo;

            // Asignar rol de Emprendedor al usuario
            var rolEmprendedor = await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == "Emprendedor");
            if (rolEmprendedor != null)
            {
                var usuarioRol = new UsuarioRol
                {
                    UsuarioId = negocio.UsuarioId,
                    RolId = rolEmprendedor.Id
                };
                // Evitar duplicados si ya lo tuviera por alguna razón
                if (!await _context.UsuarioRoles.AnyAsync(ur => ur.UsuarioId == usuarioRol.UsuarioId && ur.RolId == usuarioRol.RolId))
                {
                    _context.UsuarioRoles.Add(usuarioRol);
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<NegocioDto>> GetPrincipalesNegociosAsync()
        {
            var negocios = await _context.Negocios
                .Where(n => n.Estado == EstadoNegocio.Activo)
                .OrderBy(n => n.Id) // O cualquier otro criterio
                .Take(6)
                .ToListAsync();

            return _mapper.Map<IEnumerable<NegocioDto>>(negocios);
        }
    }
}
