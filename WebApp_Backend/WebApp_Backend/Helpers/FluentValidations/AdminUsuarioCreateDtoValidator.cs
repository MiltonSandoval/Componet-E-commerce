using FluentValidation;
using WebApp_Backend.DTOs.UsuariosDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class AdminUsuarioCreateDtoValidator : AbstractValidator<AdminUsuarioCreateDto>
    {
        public AdminUsuarioCreateDtoValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Apellido).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");
            RuleFor(x => x.Roles).NotEmpty().WithMessage("Se debe especificar al menos un rol.");
        }
    }
}
