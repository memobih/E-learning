using E_Learning.Domain.Shared;

namespace E_Learning.Domain.Errors;

public static class LearnerErrors
{
    public static Error NotFound(Guid id) => new(
        "1001",
        $"Learner with Id {id} was not found.",
        ErrorType.NotFound);

    public static readonly Error DuplicateNationalId = new(
        "3001",
        "The provided NationalId is already registered.",
        ErrorType.Conflict);
}
