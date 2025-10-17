using WebApp_Backend.DTOs.ResenasDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class ResenaCreateDtoValidator : AbstractValidator<ResenaCreateDto>
    {
        public ResenaCreateDtoValidator()
        {
            RuleFor(x => x.ProductoId).GreaterThan(0).WithMessage("El ID del producto es obligatorio.");
            RuleFor(x => x.UsuarioId).GreaterThan(0).WithMessage("El ID del usuario es obligatorio.");
            RuleFor(x => x.Calificacion).InclusiveBetween(1, 5).WithMessage("La calificación debe estar entre 1 y 5.");
            RuleFor(x => x.Comentario).NotEmpty().MaximumLength(1000).WithMessage("El comentario no puede estar vacío o superar los 1000 caracteres.");
        }
    }
}
