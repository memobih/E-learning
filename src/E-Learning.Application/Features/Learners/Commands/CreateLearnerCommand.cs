using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Learners.Commands;

public record CreateLearnerCommand(
    string FullName,
    string Email,
    string NationalId,
    string Department) : IRequest<Result<Guid>>;
