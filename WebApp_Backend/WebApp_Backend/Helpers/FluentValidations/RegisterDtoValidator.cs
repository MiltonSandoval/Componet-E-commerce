#nullable disable

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {

        #region REGLAS QUE VALIDAN LA ENTRADA DE DATOS AL MOMENTO DE REGISTRAR
        public RegisterDtoValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre es requerido")
                .Matches(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$").WithMessage("Solo se permiten letras y espacios")
                .Must(ContainVowel).WithMessage("El nombre debe contener al menos una vocal")
                .MinimumLength(2).WithMessage("El nombre debe tener al menos 2 caracteres")
                .Must((dto, nombre) =>
                { // Importante: Cambiado de 'usuario' a 'dto'
                    dto.Nombre = ConvertToUpperCase(nombre);
                    return true;
                });

            RuleFor(x => x.Apellido)
                .NotEmpty().WithMessage("El apellido es requerido")
                .Matches(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$").WithMessage("Solo se permiten letras y espacios")
                .Must(ContainVowel).WithMessage("El apellido debe contener al menos una vocal")
                .MinimumLength(2).WithMessage("El apellido debe tener al menos 2 caracteres")
                .Must((dto, apellido) =>
                { // Importante: Cambiado de 'usuario' a 'dto'
                    dto.Apellido = ConvertToUpperCase(apellido);
                    return true;
                });

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es requerido")
                .Must(ValidateEmailStructure)
                .WithMessage("El email debe tener el formato: usuario@dominio.extensión (ej: usuario@ejemplo.com)");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es requerida")
                .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres")
                .Matches("[A-Z]").WithMessage("La contraseña debe contener al menos una mayúscula")
                .Matches("[a-z]").WithMessage("La contraseña debe contener al menos una minúscula")
                .Matches("[0-9]").WithMessage("La contraseña debe contener al menos un número")
                .Matches("[^a-zA-Z0-9]").WithMessage("La contraseña debe contener al menos un carácter especial");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password).WithMessage("Las contraseñas no coinciden.");
        }
        #endregion

        // Metodos que validan y convierte a mayuscula los nombres
        private bool ContainVowel(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return name.Any(c => "aeiouáéíóúAEIOUÁÉÍÓÚ".Contains(c));
        }

        private string ConvertToUpperCase(string name)
        {
            return name?.ToUpper();
        }


        // Valida formato de correo para entrada
        private bool ValidateEmailStructure(string email)
        {
            if (string.IsNullOrEmpty(email)) return false;
            if (email.Count(c => c == '@') != 1) return false;
            var parts = email.Split('@');
            if (parts.Length != 2) return false;
            var usuario = parts[0];
            if (string.IsNullOrEmpty(usuario) || usuario.Length < 1) return false;
            var domainPart = parts[1];
            if (!domainPart.Contains('.')) return false;
            var domainParts = domainPart.Split('.');
            if (domainParts.Length < 2) return false;
            var dominio = string.Join(".", domainParts.Take(domainParts.Length - 1));
            if (string.IsNullOrEmpty(dominio) || dominio.Length < 1) return false;
            var extension = domainParts.Last();
            if (string.IsNullOrEmpty(extension) || extension.Length < 2) return false;
            return true;
        }
    }
}
