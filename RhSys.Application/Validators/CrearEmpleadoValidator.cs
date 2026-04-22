using FluentValidation;
using RhSys.Application.DTOs;

namespace RhSys.Application.Validators;

public class CrearEmpleadoValidator : AbstractValidator<CrearEmpleadoDto>
{
    public CrearEmpleadoValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.Apellido)
            .NotEmpty().WithMessage("El apellido es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress().WithMessage("El email no tiene un formato válido.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.");

        RuleFor(x => x.Salario)
            .GreaterThan(0).WithMessage("El salario debe ser mayor a 0.");

        RuleFor(x => x.FechaIngreso)
            .NotEmpty()
            .LessThanOrEqualTo(DateTime.Today).WithMessage("La fecha de ingreso no puede ser futura.");
    }
}
