using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http; 
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp_Backend.DTOs.UsuariosDTOs; 
using WebApp_Backend.Services.Usuarios; 

namespace WebApp_Backend.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))] // Using object for anonymous type
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(object))] // Using object for anonymous type
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))] // Using object for anonymous type
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                var resultado = await _usuarioService.RegisterAsync(registerDto);
                return Ok(new { message = resultado });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }


        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoginResponseDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var userDto = await _usuarioService.LoginAsync(loginDto);

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, userDto.Id.ToString()),
                    new Claim(ClaimTypes.Name, $"{userDto.Nombre} {userDto.Apellido}"),
                    new Claim(ClaimTypes.Email, userDto.Email),
                };

                foreach (var role in userDto.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true, // Para que la cookie sea persistente
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                return Ok(userDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }


        [HttpPost("logout")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new { message = "Sesión cerrada exitosamente" });
        }

        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PerfilDto))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public async Task<IActionResult> GetMyProfile()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
            {
                return Unauthorized(new { message = "No se pudo identificar al usuario a partir del token o cookie." });
            }

            try
            {
                var perfil = await _usuarioService.GetPerfilAsync(userId);
                return Ok(perfil);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        // GET PERFIL
        [HttpGet("{usuarioId}/perfil")]
        public async Task<IActionResult> GetPerfil(int usuarioId)
        {
            try
            {
                var perfil = await _usuarioService.GetPerfilAsync(usuarioId);
                return Ok(perfil);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        // ACTUALIZAR EMAIL
        [HttpPut("{usuarioId}/email")]
        public async Task<IActionResult> ActualizarEmail(int usuarioId, [FromBody] ActualizarEmailDto dto)
        {
            try
            {
                await _usuarioService.ActualizarEmailAsync(usuarioId, dto.NuevoEmail);
                return Ok(new { message = "Email actualizado exitosamente" });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        // CAMBIAR CONTRASEÑA
        [HttpPut("{usuarioId}/contrasena")]
        public async Task<IActionResult> CambiarContrasena(int usuarioId, [FromBody] CambiarContrasenaDto dto)
        {
            try
            {
                await _usuarioService.CambiarContrasenaAsync(usuarioId, dto);
                return Ok(new { message = "Contraseña actualizada exitosamente" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("GoogleCallback")
            };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("google-callback")]
        public async Task<IActionResult> GoogleCallback()
        {
            try
            {
                var userDto = await _usuarioService.AuthenticateGoogleUserAsync();

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, userDto.Id.ToString()),
                    new Claim(ClaimTypes.Name, $"{userDto.Nombre} {userDto.Apellido}"),
                    new Claim(ClaimTypes.Email, userDto.Email),
                };

                foreach (var role in userDto.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true, // Para que la cookie sea persistente
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                return Redirect("http://localhost:5173/?auth=google");
            }
            catch (Exception ex)
            {
                // Redirigir a una página de error en el frontend
                return Redirect($"http://localhost:5173/login-failed?error={Uri.EscapeDataString(ex.Message)}");
            }
        }
    }
}
