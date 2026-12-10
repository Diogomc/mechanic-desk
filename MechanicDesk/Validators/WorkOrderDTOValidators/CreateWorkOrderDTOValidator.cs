using FluentValidation;
using MechanicDesk.DTOs.WorkOrderDTO;
using System.Text.RegularExpressions;

namespace MechanicDesk.Validators.WorkOrderDTOValidators;

public class CreateWorkOrderDTOValidator : AbstractValidator<CreateWorkOrderDTO>
{
    public CreateWorkOrderDTOValidator()
    {
        RuleFor(w => w.ProblemDescription)
            .NotEmpty().WithMessage("Problem description cannot be empty.")
            .MaximumLength(500).WithMessage("Problem description cannot exceed 500 characters.");

        RuleFor(w => w.InitialDate)
            .NotEmpty().WithMessage("Initial date cannot be empty.");

        RuleFor(w => w.FinalDate)
            .GreaterThanOrEqualTo(w => w.InitialDate)
            .When(w => w.FinalDate.HasValue)
            .WithMessage("The final date cannot be earlier than the initial date.");

        RuleFor(w => w.FinalDate)
            .NotNull().WithMessage("A finished work order must have a final date.")
            .When(w => w.IsFinished);

        RuleFor(w => w.FinalDate)
            .Null().WithMessage("A work order in progress cannot have a final date.")
            .When(w => !w.IsFinished);

        RuleFor(w => w.WorkerName)
            .NotEmpty().WithMessage("Worker name cannot be empty.")
            .MaximumLength(20).WithMessage("Worker name cannot exceed 20 characters.");

        RuleFor(w => w.LicencePlate)
            .NotEmpty().WithMessage("Licence plate is required.")
            .Must(p => Regex.IsMatch(
                (p ?? "").Replace("-", "").ToUpperInvariant(),
                @"^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$"))
            .WithMessage("Invalid licence plate format.");

        RuleFor(w => w.ClientId)
            .GreaterThan(0).WithMessage("A valid Client Id is required.");
    }
}
