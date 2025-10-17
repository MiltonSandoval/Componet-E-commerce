using FluentValidation;
using System;
using WebApp_Backend.DTOs.MetodosPagosDTOs;

namespace WebApp_Backend.Helpers.FluentValidations
{
    public class MetodoPagoCreateDtoValidator : AbstractValidator<MetodoPagoCreateDto>
    {
        public MetodoPagoCreateDtoValidator()
        {
            RuleFor(x => x.NumeroTarjeta).NotEmpty().CreditCard().WithMessage("El número de tarjeta no es válido.");
            RuleFor(x => x.MesExpiracion).InclusiveBetween(1, 12).WithMessage("El mes de expiración debe estar entre 1 y 12.");
            RuleFor(x => x.AnoExpiracion).Must(BeAValidYear).WithMessage("El año de expiración no puede ser en el pasado.");
            RuleFor(x => x.NombreTitular).NotEmpty().MaximumLength(200);
        }

                                private bool BeAValidYear(int year)

                                {

                                    return year >= DateTime.Now.Year;

                                }

                            }}
