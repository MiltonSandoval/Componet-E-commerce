using WebApp_Backend.DTOs.TrabajadoresDTOs;

namespace WebApp_Backend.Services.Trabajadores
{
    public class TrabajadorService : ITrabajadorService
    {
        private readonly WebAppContext _context;
        private readonly IMapper _mapper;

        public TrabajadorService(WebAppContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TrabajadorDto> CreateAsync(TrabajadorCreateDto dto, int emprendedorId)
        {
            // 1. Verificar que el negocio existe y pertenece al emprendedor
            var negocio = await _context.Negocios
                .FirstOrDefaultAsync(n => n.Id == dto.NegocioId && n.UsuarioId == emprendedorId);

            if (negocio == null)
            {
                throw new ArgumentException("Negocio no encontrado o no pertenece al emprendedor");
            }

            // 2. Buscar usuario por email
            var usuario = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (usuario == null)
            {
                throw new ArgumentException("Usuario no encontrado con ese email");
            }

            // 3. Verificar que no sea ya trabajador de este negocio
            var yaEsTrabajador = await _context.Trabajadores
                .AnyAsync(t => t.NegocioId == dto.NegocioId && t.UsuarioId == usuario.Id);

            if (yaEsTrabajador)
            {
                throw new InvalidOperationException("Este usuario ya es trabajador de este negocio");
            }

            // 4. Crear trabajador
            var trabajador = new Trabajador
            {
                NegocioId = dto.NegocioId,
                UsuarioId = usuario.Id
            };

            await _context.Trabajadores.AddAsync(trabajador);

            // 5. Agregar rol "Trabajador" si no lo tiene
            var rolTrabajador = await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == "Trabajador");
            if (rolTrabajador == null)
            {
                throw new InvalidOperationException("El rol 'Trabajador' no existe en la base de datos");
            }

            var tieneRolTrabajador = usuario.UsuarioRoles.Any(ur => ur.RolId == rolTrabajador.Id);
            if (!tieneRolTrabajador)
            {
                var usuarioRol = new UsuarioRol
                {
                    UsuarioId = usuario.Id,
                    RolId = rolTrabajador.Id
                };
                await _context.UsuarioRoles.AddAsync(usuarioRol);
            }

            await _context.SaveChangesAsync();

            // 6. Cargar relaciones para el DTO
            await _context.Entry(trabajador).Reference(t => t.Usuario).LoadAsync();
            await _context.Entry(trabajador).Reference(t => t.Negocio).LoadAsync();

            return new TrabajadorDto
            {
                Id = trabajador.Id,
                NegocioId = trabajador.NegocioId,
                UsuarioId = trabajador.UsuarioId,
                NombreCompleto = $"{trabajador.Usuario.Nombre} {trabajador.Usuario.Apellido}",
                Email = trabajador.Usuario.Email,
                Telefono = trabajador.Usuario.Telefono,
                NombreNegocio = trabajador.Negocio.Nombre
            };
        }

        public async Task<IEnumerable<TrabajadorDto>> GetAllByNegocioAsync(int negocioId)
        {
            var trabajadores = await _context.Trabajadores
                .Include(t => t.Usuario)
                .Include(t => t.Negocio)
                .Where(t => t.NegocioId == negocioId)
                .ToListAsync();

            return trabajadores.Select(t => new TrabajadorDto
            {
                Id = t.Id,
                NegocioId = t.NegocioId,
                UsuarioId = t.UsuarioId,
                NombreCompleto = $"{t.Usuario.Nombre} {t.Usuario.Apellido}",
                Email = t.Usuario.Email,
                Telefono = t.Usuario.Telefono,
                NombreNegocio = t.Negocio.Nombre
            });
        }

        public async Task<TrabajadorDto> GetByIdAsync(int id)
        {
            var trabajador = await _context.Trabajadores
                .Include(t => t.Usuario)
                .Include(t => t.Negocio)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trabajador == null)
            {
                return null;
            }

            return new TrabajadorDto
            {
                Id = trabajador.Id,
                NegocioId = trabajador.NegocioId,
                UsuarioId = trabajador.UsuarioId,
                NombreCompleto = $"{trabajador.Usuario.Nombre} {trabajador.Usuario.Apellido}",
                Email = trabajador.Usuario.Email,
                Telefono = trabajador.Usuario.Telefono,
                NombreNegocio = trabajador.Negocio.Nombre
            };
        }

        public async Task<bool> DeleteAsync(int id, int emprendedorId)
        {
            var trabajador = await _context.Trabajadores
                .Include(t => t.Negocio)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trabajador == null)
            {
                return false;
            }

            // Verificar que el negocio pertenece al emprendedor
            if (trabajador.Negocio.UsuarioId != emprendedorId)
            {
                throw new UnauthorizedAccessException("No tienes permiso para eliminar este trabajador");
            }

            _context.Trabajadores.Remove(trabajador);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> VerificarEsDuenoNegocioAsync(int usuarioId, int negocioId)
        {
            return await _context.Negocios.AnyAsync(n => n.Id == negocioId && n.UsuarioId == usuarioId);
        }
    }
}