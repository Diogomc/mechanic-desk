using FluentValidation;
using MechanicDesk.DTOs.WorkOrderDTO;

namespace MechanicDesk.Validators.WorkOrderDTOValidators;

public class UpdateWorkOrderDTOValidator : AbstractValidator<UpdateWorkOrderDTO>
{
    public UpdateWorkOrderDTOValidator()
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

        RuleFor(w => w.CarId)
            .GreaterThan(0).WithMessage("A valid Car Id is required.");

        RuleFor(w => w.ClientId)
            .GreaterThan(0).WithMessage("A valid Client Id is required.");
    }
}
