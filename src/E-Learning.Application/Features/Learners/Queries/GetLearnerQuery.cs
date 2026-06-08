using E_Learning.Application.DTOs;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Learners.Queries;

public record GetLearnerQuery(Guid Id) : IRequest<Result<LearnerResponse>>;
