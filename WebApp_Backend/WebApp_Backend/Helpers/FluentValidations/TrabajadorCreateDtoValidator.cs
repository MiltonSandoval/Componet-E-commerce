using WebApp_Backend.DTOs.TrabajadoresDTOs;

namespace WebApp_Backend.Validators
{
    public class TrabajadorCreateDtoValidator : AbstractValidator<TrabajadorCreateDto>
    {
        public TrabajadorCreateDtoValidator()
        {
            RuleFor(x => x.NegocioId)
                .GreaterThan(0).WithMessage("El ID del negocio debe ser mayor a 0");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es requerido")
                .EmailAddress().WithMessage("El email no tiene un formato válido")
                .MaximumLength(100).WithMessage("El email no puede exceder 100 caracteres");
        }
    }
}