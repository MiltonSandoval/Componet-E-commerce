namespace WebApp_Backend.Validators
{
    public class ActualizarEmailDtoValidator : AbstractValidator<ActualizarEmailDto>
    {
        public ActualizarEmailDtoValidator()
        {
            RuleFor(x => x.NuevoEmail)
                .NotEmpty().WithMessage("El email es requerido")
                .EmailAddress().WithMessage("El formato del email no es válido")
                .MaximumLength(100).WithMessage("El email no puede exceder 100 caracteres");
        }
    }
}