using FluentValidation;

namespace E_Learning.Application.Features.Enrollments.Commands;

public class CreateEnrollmentCommandValidator : AbstractValidator<CreateEnrollmentCommand>
{
    public CreateEnrollmentCommandValidator()
    {
        RuleFor(x => x.LearnerId).NotEmpty().WithMessage("LearnerId is required.");
        RuleFor(x => x.CourseId).NotEmpty().WithMessage("CourseId is required.");
    }
}
