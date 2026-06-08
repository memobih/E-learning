using E_Learning.Application.Interfaces;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Courses.Commands;

public record CreateCourseCommand(
    string Title,
    string Description,
    int DurationHours,
    bool RequiresApproval,
    bool IsActive) : IRequest<Result<Guid>>, IAuthorizedRequest
{
    public string[] AllowedRoles => ["Admin"];
}
