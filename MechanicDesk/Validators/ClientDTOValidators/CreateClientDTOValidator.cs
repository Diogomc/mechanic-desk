using FluentValidation;
using MechanicDesk.DTOs.ClientDTO;

namespace MechanicDesk.Validators.ClientDTOValidators;

public class CreateClientDTOValidator : AbstractValidator<CreateClientDTO>
{
    public CreateClientDTOValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

        RuleFor(c => c.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\d{10,11}$").WithMessage("The phone number must have 10 or 11 digits.");

        RuleFor(c => c.BirthDate)
            .Must(d => d.Date <= DateTime.Today.AddYears(-18))
            .WithMessage("The client must be at least 18 years old.");

       RuleFor(c => c.UserName)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(3).WithMessage("The username must be at least 3 characters long.")
            .MaximumLength(20).WithMessage("The username cannot exceed 20 characters.");

       RuleFor(c => c.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("The password must be at least 8 characters long.")
            .MaximumLength(16).WithMessage("The password cannot exceed 16 characters.");
    }
}
