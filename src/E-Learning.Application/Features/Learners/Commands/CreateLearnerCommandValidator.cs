using FluentValidation;

namespace E_Learning.Application.Features.Learners.Commands;

public class CreateLearnerCommandValidator : AbstractValidator<CreateLearnerCommand>
{
    public CreateLearnerCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().WithMessage("FullName is required.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("A valid Email is required.");
        RuleFor(x => x.NationalId).NotEmpty().WithMessage("NationalId is required.");
    }
}
