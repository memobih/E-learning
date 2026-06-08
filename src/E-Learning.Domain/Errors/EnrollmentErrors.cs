using E_Learning.Domain.Shared;

namespace E_Learning.Domain.Errors;

public static class EnrollmentErrors
{
    public static readonly Error NotFound = new(
        "103",
        "Enrollment not found.",
        ErrorType.NotFound);

    public static readonly Error InvalidStatus = new(
        "402",
        "Only PendingApproval enrollments can be approved or rejected.",
        ErrorType.Failure);

    public static readonly Error ReasonRequired = new(
        "404",
        "A reason must be provided when rejecting an enrollment.",
        ErrorType.Failure);

    public static readonly Error CourseInactive = new(
        "405",
        "Cannot enroll in an inactive course.",
        ErrorType.Failure);

    public static readonly Error AlreadyEnrolled = new(
        "302",
        "Learner is already enrolled in this course.",
        ErrorType.Conflict);
}
