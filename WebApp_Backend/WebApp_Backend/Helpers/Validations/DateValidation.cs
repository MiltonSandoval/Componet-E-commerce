public class DateValidation : AbstractValidator<Usuario>
{
    public DateValidation()
    {
        RuleFor(x => x.FechaCreacion)
            .NotEmpty().WithMessage("La fecha es requerida")
            .Must(BeAValidDate).WithMessage("La fecha no es válida")
            .LessThan(new DateTime(3000, 12, 31)).WithMessage("El año no puede exceder 3000")
            .GreaterThan(new DateTime(1900, 1, 1)).WithMessage("La fecha debe ser posterior a 1900");
    }

    private bool BeAValidDate(DateTime date)
    {
        return date != default(DateTime);
    }
}