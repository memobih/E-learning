using FluentValidation;

namespace E_Learning.Application.Features.Courses.Commands;

public class CreateCourseCommandValidator : AbstractValidator<CreateCourseCommand>
{
    public CreateCourseCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.");
        RuleFor(x => x.DurationHours).GreaterThan(0).WithMessage("DurationHours must be greater than zero.");
    }
}
