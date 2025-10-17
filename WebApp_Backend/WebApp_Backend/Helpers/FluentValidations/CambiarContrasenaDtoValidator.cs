namespace WebApp_Backend.Validators
{
    public class CambiarContrasenaDtoValidator : AbstractValidator<CambiarContrasenaDto>
    {
        public CambiarContrasenaDtoValidator()
        {
            RuleFor(x => x.ContrasenaActual)
                .NotEmpty().WithMessage("La contraseña actual es requerida");

            RuleFor(x => x.NuevaContrasena)
                .NotEmpty().WithMessage("La nueva contraseña es requerida")
                .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres")
                .Matches(@"[A-Z]").WithMessage("La contraseña debe contener al menos una mayúscula")
                .Matches(@"[a-z]").WithMessage("La contraseña debe contener al menos una minúscula")
                .Matches(@"[0-9]").WithMessage("La contraseña debe contener al menos un número");

            RuleFor(x => x.ConfirmarNuevaContrasena)
                .NotEmpty().WithMessage("Debe confirmar la nueva contraseña")
                .Equal(x => x.NuevaContrasena).WithMessage("Las contraseñas no coinciden");
        }
    }
}