using WebApp_Backend.DTOs.PedidosNegocioDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class UpdatePedidoNegocioEstadoDtoValidator : AbstractValidator<UpdatePedidoNegocioEstadoDto>
    {
        public UpdatePedidoNegocioEstadoDtoValidator()
        {
            RuleFor(x => x.NuevoEstado)
                .NotEmpty().WithMessage("El nuevo estado es obligatorio.")
                .Must(BeAValidEstado).WithMessage("El estado proporcionado no es válido. Valores permitidos: Pendiente, Confirmado, Enviado, Entregado, Rechazado.");
        }

        private bool BeAValidEstado(string estado)
        {
            // Ignora mayúsculas/minúsculas al validar
            return Enum.TryParse(typeof(EstadoPedidoNegocio), estado, true, out _);
        }
    }
}
