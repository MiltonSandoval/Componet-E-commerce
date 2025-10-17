using System.Security;
using System.Security.Claims;

namespace WebApp_Backend.Services.Usuarios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly WebAppContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsuarioService(WebAppContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<LoginResponseDto> AuthenticateGoogleUserAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null || !httpContext.User.Identity.IsAuthenticated)
            {
                throw new SecurityException("No se pudo autenticar al usuario con Google.");
            }

            var claims = httpContext.User.Claims;
            var googleId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var nombre = claims.FirstOrDefault(c => c.Type == ClaimTypes.GivenName)?.Value;
            var apellido = claims.FirstOrDefault(c => c.Type == ClaimTypes.Surname)?.Value;

            if (string.IsNullOrEmpty(googleId) || string.IsNullOrEmpty(email))
            {
                throw new SecurityException("No se pudo obtener la información de Google.");
            }

            // Buscar al usuario por su GoogleId
            var usuario = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                .FirstOrDefaultAsync(u => u.GoogleId == googleId);

            if (usuario == null)
            {
                // Si no existe por GoogleId, buscar por email para vincular la cuenta
                usuario = await _context.Usuarios
                    .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (usuario != null)
                {
                    // El usuario ya existe por email, vinculamos su GoogleId
                    usuario.GoogleId = googleId;
                }
                else
                {
                    // El usuario es completamente nuevo, lo creamos
                    usuario = new Usuario
                    {
                        Nombre = nombre ?? "",
                        Apellido = apellido ?? "",
                        Email = email,
                        GoogleId = googleId,
                        ContrasenaHash = "EXT_AUTH", // No tiene contraseña local
                        FechaCreacion = DateTime.UtcNow
                    };
                    await _context.Usuarios.AddAsync(usuario);
                    await _context.SaveChangesAsync(); // Guardar para obtener el Id del usuario

                    // Asignar rol de Cliente por defecto
                    var rolCliente = await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == "Cliente");
                    if (rolCliente != null)
                    {
                        var usuarioRol = new UsuarioRol { UsuarioId = usuario.Id, RolId = rolCliente.Id };
                        await _context.UsuarioRoles.AddAsync(usuarioRol);
                    }
                }
                await _context.SaveChangesAsync();

                // Recargar los roles del usuario si es necesario
                usuario.UsuarioRoles = await _context.UsuarioRoles.Where(ur => ur.UsuarioId == usuario.Id).Include(ur => ur.Rol).ToListAsync();
            }

            // Devolver el DTO de respuesta, el token se generará en el controlador
            return new LoginResponseDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Email = usuario.Email,
                Roles = usuario.UsuarioRoles.Select(ur => ur.Rol.Nombre).ToList()
            };
        }

        public async Task<UsuarioAdminDto> UpdateUsuarioAdminAsync(int usuarioId, AdminUsuarioUpdateDto updateDto)
        {
            if (updateDto.Roles == null || !updateDto.Roles.Any())
            {
                throw new ArgumentException("Se debe especificar al menos un rol.");
            }

            var usuario = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                .FirstOrDefaultAsync(u => u.Id == usuarioId);

            if (usuario == null) throw new ArgumentException("Usuario no encontrado.");

            // Verificar que el email no esté en uso por OTRO usuario
            var emailExiste = await _context.Usuarios.AnyAsync(u => u.Email == updateDto.Email && u.Id != usuarioId);
            if (emailExiste) throw new ArgumentException("El email ya está en uso por otro usuario.");

            // Actualizar propiedades básicas
            usuario.Nombre = updateDto.Nombre;
            usuario.Apellido = updateDto.Apellido;
            usuario.Email = updateDto.Email;
            usuario.Telefono = updateDto.Telefono ?? usuario.Telefono;

            // Sincronizar roles
            var rolesNuevosNombres = updateDto.Roles.ToHashSet();
            var rolesActuales = usuario.UsuarioRoles.Select(ur => ur.Rol.Nombre).ToHashSet();

            var rolesParaAgregarNombres = rolesNuevosNombres.Except(rolesActuales).ToList();
            var rolesParaQuitarNombres = rolesActuales.Except(rolesNuevosNombres).ToList();

            // Quitar roles que ya no están
            if (rolesParaQuitarNombres.Any())
            {
                var rolesParaQuitar = usuario.UsuarioRoles.Where(ur => rolesParaQuitarNombres.Contains(ur.Rol.Nombre)).ToList();
                _context.UsuarioRoles.RemoveRange(rolesParaQuitar);
            }

            // Agregar roles nuevos
            if (rolesParaAgregarNombres.Any())
            {
                var rolesParaAgregar = await _context.Roles.Where(r => rolesParaAgregarNombres.Contains(r.Nombre)).ToListAsync();
                
                // Validar que todos los roles nuevos se encontraron en la BD
                if (rolesParaAgregar.Count != rolesParaAgregarNombres.Count)
                {
                    var rolesNoEncontrados = rolesParaAgregarNombres.Except(rolesParaAgregar.Select(r => r.Nombre));
                    throw new ArgumentException($"Los siguientes roles no son válidos: {string.Join(", ", rolesNoEncontrados)}");
                }

                foreach (var rol in rolesParaAgregar)
                {
                    _context.UsuarioRoles.Add(new UsuarioRol { UsuarioId = usuario.Id, RolId = rol.Id });
                }
            }

            await _context.SaveChangesAsync();

            // Cargar datos actualizados para la respuesta
            var usuarioActualizado = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                .FirstAsync(u => u.Id == usuario.Id);

            return _mapper.Map<UsuarioAdminDto>(usuarioActualizado);
        }

        public async Task<UsuarioAdminDto> CreateUsuarioAdminAsync(AdminUsuarioCreateDto createDto)
        {
            var existeEmail = await _context.Usuarios.AnyAsync(u => u.Email == createDto.Email);
            if (existeEmail)
            {
                throw new ArgumentException("El email ya está registrado");
            }

            var usuario = new Usuario
            {
                Nombre = createDto.Nombre,
                Apellido = createDto.Apellido,
                Email = createDto.Email,
                Telefono = createDto.Telefono ?? "",
                ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(createDto.Password),
                FechaCreacion = DateTime.UtcNow
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync(); // Guardar para obtener el ID

            // Asignar roles
            var rolesEncontrados = await _context.Roles.Where(r => createDto.Roles.Contains(r.Nombre)).ToListAsync();
            if (rolesEncontrados.Count != createDto.Roles.Count)
            {
                // Opcional: podrías lanzar un error más específico sobre qué roles no se encontraron
                throw new ArgumentException("Uno o más de los roles especificados no son válidos.");
            }

            foreach (var rol in rolesEncontrados)
            {
                _context.UsuarioRoles.Add(new UsuarioRol { UsuarioId = usuario.Id, RolId = rol.Id });
            }

            await _context.SaveChangesAsync();

            // Cargar los datos para la respuesta
            var usuarioCreado = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                .FirstAsync(u => u.Id == usuario.Id);

            return _mapper.Map<UsuarioAdminDto>(usuarioCreado);
        }

        public async Task<IEnumerable<UsuarioAdminDto>> GetAllUsuariosAdminAsync(string? searchTerm)
        {
            var query = _context.Usuarios
                .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(u => 
                    u.Nombre.Contains(searchTerm) || 
                    u.Apellido.Contains(searchTerm) || 
                    u.Email.Contains(searchTerm));
            }

            var usuarios = await query.OrderBy(u => u.Apellido).ThenBy(u => u.Nombre).ToListAsync();
            
            return _mapper.Map<IEnumerable<UsuarioAdminDto>>(usuarios);
        }

        public async Task<string> RegisterAsync(RegisterDto registerDto)
        {
            if (registerDto.Password != registerDto.ConfirmPassword)
            {
                throw new ArgumentException("Las contraseñas no coinciden");
            }

            var existeEmail = await _context.Usuarios
                .AnyAsync(u => u.Email == registerDto.Email);

            if (existeEmail)
            {
                throw new ArgumentException("El email ya está registrado");
            }

            var usuario = _mapper.Map<Usuario>(registerDto);

            usuario.ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
            usuario.Telefono = "";

            usuario.FechaCreacion = DateTime.Now;
            usuario.GoogleId = null;

            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();

            var rolCliente = await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == "Cliente");
            if (rolCliente == null)
            {
                throw new InvalidOperationException("El rol 'Cliente' no existe y no se puede asignar.");
            }

            var usuarioRol = new UsuarioRol
            {
                UsuarioId = usuario.Id,
                RolId = rolCliente.Id
            };

            await _context.UsuarioRoles.AddAsync(usuarioRol);
            await _context.SaveChangesAsync();

            return "Usuario registrado exitosamente";
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, usuario.ContrasenaHash))
            {
                throw new ArgumentException("Credenciales inválidas");
            }

            var response = new LoginResponseDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Email = usuario.Email,
                Roles = usuario.UsuarioRoles.Select(ur => ur.Rol.Nombre).ToList()
            };

            return response;
        }
        public async Task<PerfilDto> GetPerfilAsync(int usuarioId)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == usuarioId);

            if (usuario == null)
            {
                throw new ArgumentException("Usuario no encontrado");
            }

            return new PerfilDto
            {
                Id = usuario.Id,
                NombreCompleto = $"{usuario.Nombre} {usuario.Apellido}",
                Email = usuario.Email,
                Telefono = usuario.Telefono ?? ""
            };
        }

        public async Task ActualizarEmailAsync(int usuarioId, string nuevoEmail)
        {
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
            {
                throw new ArgumentException("Usuario no encontrado");
            }

            // Verificar que el email no esté en uso
            var emailExiste = await _context.Usuarios
                .AnyAsync(u => u.Email == nuevoEmail && u.Id != usuarioId);

            if (emailExiste)
            {
                throw new InvalidOperationException("El email ya está en uso");
            }

            usuario.Email = nuevoEmail;
            await _context.SaveChangesAsync();
        }

        public async Task CambiarContrasenaAsync(int usuarioId, CambiarContrasenaDto dto)
        {
            if (dto.NuevaContrasena != dto.ConfirmarNuevaContrasena)
            {
                throw new ArgumentException("Las contraseñas no coinciden");
            }

            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
            {
                throw new ArgumentException("Usuario no encontrado");
            }

            // Verificar contraseña actual
            if (!BCrypt.Net.BCrypt.Verify(dto.ContrasenaActual, usuario.ContrasenaHash))
            {
                throw new ArgumentException("La contraseña actual es incorrecta");
            }

            // Actualizar contraseña
            usuario.ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(dto.NuevaContrasena);
            await _context.SaveChangesAsync();
        }
    }

}