using FluentValidation;
using WebApp_Backend.DTOs.CategoriasDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class CategoriaUpdateDtoValidator : AbstractValidator<CategoriaUpdateDto>
    {
        public CategoriaUpdateDtoValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100).WithMessage("El nombre de la categoría es obligatorio y no puede exceder los 100 caracteres.");
        }
    }
}
