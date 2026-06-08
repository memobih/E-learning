using E_Learning.Domain.Enums;

namespace E_Learning.Application.DTOs;

public class EnrollmentResponse
{
    public Guid Id { get; set; }
    public Guid LearnerId { get; set; }
    public Guid CourseId { get; set; }
    public EnrollmentStatus Status { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public DateTime? DecisionDate { get; set; }
    public string? DecisionReason { get; set; }

    public LearnerBasicInfo Learner { get; set; } = null!;
    public CourseBasicInfo Course { get; set; } = null!;
}

public class LearnerBasicInfo
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class CourseBasicInfo
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool RequiresApproval { get; set; }
}
