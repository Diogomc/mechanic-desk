using FluentValidation;
using MechanicDesk.DTOs.RegisterDTO;
using MechanicDesk.Models;

namespace MechanicDesk.Validators;

public class RegisterValidator : AbstractValidator<RegisterDTO>
{
    public RegisterValidator()
    {
        RuleFor(u => u.UserName)
            .NotEmpty().WithMessage("Username is required")
            .MinimumLength(3).WithMessage("the username can't be less than 3 characters")
            .MaximumLength(20).WithMessage("The username can't be more than 20 characters");

        RuleFor(u => u.Password)
            .NotEmpty().WithMessage("The password is required")
            .MinimumLength(8).WithMessage("Your password length must be at least 8")
            .MaximumLength(16).WithMessage("Your password length must not exceed 16");


        RuleFor(u => u.Role)
            .NotEmpty().WithMessage("The role is required")
            .Must(r =>  r != null && Roles.StaffOnly.Contains(r.ToLowerInvariant()))
            .WithMessage($"Role must be one of: {string.Join(", ", Roles.StaffOnly)}");
        

    }
}
