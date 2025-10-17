using WebApp_Backend.DTOs.ProductosDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class ProductoCreateDtoValidator : AbstractValidator<ProductoCreateDto>
    {
        public ProductoCreateDtoValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre es requerido.")
                .Matches("^[a-zA-Z0-9- ]+$").WithMessage("El nombre solo puede contener letras, números y guiones.");

            RuleFor(x => x.Descripcion)
                .NotEmpty().WithMessage("La descripción es requerida.")
                .Matches("^[a-zA-Z0-9-., ]+$").WithMessage("La descripción solo puede contener letras, números, puntos, comas y guiones.");

            RuleFor(x => x.CantidadStock)
                .NotEmpty().WithMessage("La cantidad en stock es requerida.")
                .GreaterThan(0).WithMessage("La cantidad en stock debe ser mayor a 0.");

            RuleFor(x => x.Precio)
                .NotEmpty().WithMessage("El precio es requerido.")
                .GreaterThan(0).WithMessage("El precio debe ser mayor a 0.");

            RuleFor(x => x.Imagen)
                .NotEmpty().WithMessage("La imagen es requerida.");
        }
    }
}
