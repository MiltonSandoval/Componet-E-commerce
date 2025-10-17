namespace WebApp_Backend.Services.Usuarios
{
    public interface IUsuarioService
    {
        Task<string> RegisterAsync(RegisterDto registerDto);
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
        Task<PerfilDto> GetPerfilAsync(int usuarioId);
        Task ActualizarEmailAsync(int usuarioId, string nuevoEmail);
        Task CambiarContrasenaAsync(int usuarioId, CambiarContrasenaDto dto);
        Task<LoginResponseDto> AuthenticateGoogleUserAsync();
        Task<IEnumerable<UsuarioAdminDto>> GetAllUsuariosAdminAsync(string? searchTerm);
        Task<UsuarioAdminDto> CreateUsuarioAdminAsync(AdminUsuarioCreateDto createDto);
        Task<UsuarioAdminDto> UpdateUsuarioAdminAsync(int usuarioId, AdminUsuarioUpdateDto updateDto);
    }
}
