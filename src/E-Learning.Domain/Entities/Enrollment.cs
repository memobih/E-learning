using E_Learning.Domain.Enums;

namespace E_Learning.Domain.Entities;

public class Enrollment
{
    public Guid Id { get; set; }
    public Guid LearnerId { get; set; }
    public Guid CourseId { get; set; }
    public EnrollmentStatus Status { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public DateTime? DecisionDate { get; set; }
    public string? DecisionReason { get; set; }

    public Learner Learner { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
