using E_Learning.Application.Interfaces;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Enrollments.Commands;

public record CreateEnrollmentCommand(Guid LearnerId, Guid CourseId) : IRequest<Result<Guid>>, IAuthorizedRequest
{
    public string[] AllowedRoles => ["Learner"];
}
