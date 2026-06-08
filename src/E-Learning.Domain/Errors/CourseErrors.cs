using E_Learning.Domain.Shared;

namespace E_Learning.Domain.Errors;

public static class CourseErrors
{
    public static Error NotFound(Guid id) => new(
        "102",
        $"Course with Id {id} was not found.",
        ErrorType.NotFound);
}
