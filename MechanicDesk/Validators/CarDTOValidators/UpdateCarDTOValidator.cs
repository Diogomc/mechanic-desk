using FluentValidation;
using MechanicDesk.DTOs.CarDTO;
using System.Text.RegularExpressions;

namespace MechanicDesk.Validators.CarDTOValidators;

public class UpdateCarDTOValidator : AbstractValidator<UpdateCarDTO>
{
    public UpdateCarDTOValidator()
    {
        RuleFor(c => c.Model)
            .NotEmpty().WithMessage("Car model is required.")
            .MaximumLength(20).WithMessage("Car model cannot exceed 20 characters.");

        RuleFor(c => c.Brand)
            .NotEmpty().WithMessage("Car brand is required.")
            .MaximumLength(20).WithMessage("Car brand cannot exceed 20 characters.");

        RuleFor(c => c.Year)
            .Must(y => y > 1900 && y <= DateTime.Today.Year + 1)
            .WithMessage("Invalid car year.");

        RuleFor(c => c.LicencePlate)
            .NotEmpty().WithMessage("Licence plate is required.")
            .Must(p => Regex.IsMatch(
                (p ?? "").Replace("-", "").ToUpperInvariant(),
                @"^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$"))
            .WithMessage("Invalid licence plate format.");

        RuleFor(c => c.ClientId)
            .GreaterThan(0).WithMessage("A valid Client Id is required.");
    }
}
