using E_Learning.Application.Interfaces;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Courses.Commands;

public record DeleteCourseCommand(Guid Id) : IRequest<Result>, IAuthorizedRequest
{
    public string[] AllowedRoles => ["Admin"];
}
