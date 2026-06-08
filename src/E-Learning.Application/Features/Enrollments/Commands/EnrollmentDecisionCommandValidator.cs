using E_Learning.Domain.Enums;
using FluentValidation;

namespace E_Learning.Application.Features.Enrollments.Commands;

public class EnrollmentDecisionCommandValidator : AbstractValidator<EnrollmentDecisionCommand>
{
    public EnrollmentDecisionCommandValidator()
    {
        RuleFor(x => x.EnrollmentId).NotEmpty();
        RuleFor(x => x.Decision)
            .Must(x => x == EnrollmentStatus.Approved || x == EnrollmentStatus.Rejected)
            .WithMessage("Decision must be Approved or Rejected.");
    }
}
