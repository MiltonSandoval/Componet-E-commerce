
using global::WebApp_Backend.DTOs.CarritoDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class ActualizarCantidadDtoValidator : AbstractValidator<ActualizarCantidadDto>
    {
        public ActualizarCantidadDtoValidator()
        {
            RuleFor(x => x.CarritoItemId)
                .GreaterThan(0).WithMessage("El ID del item debe ser mayor a 0");

            RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0")
                .LessThanOrEqualTo(100).WithMessage("La cantidad máxima es 100 unidades");
        }
    }
}

