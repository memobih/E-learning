using FluentValidation;

namespace E_Learning.Application.Features.Courses.Commands;

public class UpdateCourseCommandValidator : AbstractValidator<UpdateCourseCommand>
{
    public UpdateCourseCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Course Id is required.");
        RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.");
        RuleFor(x => x.DurationHours).GreaterThan(0).WithMessage("DurationHours must be greater than zero.");
    }
}
