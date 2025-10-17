using WebApp_Backend.DTOs.CarritoDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class AgregarProductoDtoValidator : AbstractValidator<AgregarProductoDto>
    {
        public AgregarProductoDtoValidator()
        {
            RuleFor(x => x.ProductoId)
                .GreaterThan(0).WithMessage("El Id del producto tiene que ser mayor a 0");

            RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad del producto tiene que ser mayor a 0")
                .LessThanOrEqualTo(100).WithMessage("La cantidad máxima es 100 unidades por producto");
        }
    }
}
