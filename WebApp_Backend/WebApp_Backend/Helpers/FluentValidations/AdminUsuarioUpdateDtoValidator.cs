using FluentValidation;
using WebApp_Backend.DTOs.UsuariosDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class AdminUsuarioUpdateDtoValidator : AbstractValidator<AdminUsuarioUpdateDto>
    {
        public AdminUsuarioUpdateDtoValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Apellido).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Roles).NotNull().NotEmpty().WithMessage("La lista de roles es requerida y no puede estar vacía.");
        }
    }
}
