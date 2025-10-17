using WebApp_Backend.DTOs.PedidosDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class CheckoutDtoValidator : AbstractValidator<CheckoutDto>
    {
        public CheckoutDtoValidator()
        {
            RuleFor(x => x.CarritoId).GreaterThan(0).WithMessage("El ID del carrito es obligatorio.");
            RuleFor(x => x.DireccionEntrega).NotEmpty().MaximumLength(500).WithMessage("La dirección de entrega es obligatoria.");

            RuleFor(x => x.DatosFactura).NotNull().WithMessage("Los datos de facturación son obligatorios.");

            When(x => x.DatosFactura != null, () =>
            {
                RuleFor(x => x.DatosFactura.Nombre).NotEmpty().WithMessage("El nombre para la factura es obligatorio.");
                RuleFor(x => x.DatosFactura.CiNit).NotEmpty().WithMessage("El CI/NIT para la factura es obligatorio.");
                RuleFor(x => x.DatosFactura.Correo).NotEmpty().EmailAddress().WithMessage("El correo para la factura es inválido.");
            });
        }
    }
}
