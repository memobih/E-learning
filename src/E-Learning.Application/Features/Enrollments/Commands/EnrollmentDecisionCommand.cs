using E_Learning.Application.Interfaces;
using E_Learning.Domain.Enums;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Enrollments.Commands;

public record EnrollmentDecisionCommand(
    [property: System.Text.Json.Serialization.JsonIgnore] Guid EnrollmentId,
    EnrollmentStatus Decision,
    string? Reason) : IRequest<Result>, IAuthorizedRequest
{
    public string[] AllowedRoles => ["Manager"];
}
