using WebApp_Backend.DTOs.CategoriasDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class CategoriaCreateDtoValidator : AbstractValidator<CategoriaCreateDto>
    {
        public CategoriaCreateDtoValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre de la categoría es requerido.")
                .MaximumLength(20).WithMessage("El nombre no puede tener más de 20 caracteres.")
                .Matches("^[a-zA-Z ]+$").WithMessage("El nombre solo puede contener letras y espacios.");

            RuleFor(x => x.Imagen)
                .NotEmpty().WithMessage("La imagen de la categoría es requerida.");
        }
    }
}
