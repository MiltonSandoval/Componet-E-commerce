using WebApp_Backend.DTOs.NegociosDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class NegocioCreateDtoValidator : AbstractValidator<NegocioCreateDto>
    {
        public NegocioCreateDtoValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre del negocio es requerido.");

            RuleFor(x => x.TelefonoNegocio)
                .NotEmpty().WithMessage("El teléfono del negocio es requerido.");

            RuleFor(x => x.Ubicacion)
                .NotEmpty().WithMessage("La ubicación es requerida.");

            RuleFor(x => x.ImagenPerfil)
                .NotEmpty().WithMessage("La foto de perfil es requerida.");
        }
    }
}
