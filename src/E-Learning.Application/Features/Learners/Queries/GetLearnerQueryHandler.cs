using E_Learning.Application.DTOs;
using E_Learning.Domain.Errors;
using E_Learning.Domain.Repositories;
using E_Learning.Domain.Shared;
using Mapster;
using MediatR;

namespace E_Learning.Application.Features.Learners.Queries;

internal sealed class GetLearnerQueryHandler : IRequestHandler<GetLearnerQuery, Result<LearnerResponse>>
{
    private readonly ILearnerRepository _learnerRepository;

    public GetLearnerQueryHandler(ILearnerRepository learnerRepository)
    {
        _learnerRepository = learnerRepository;
    }

    public async Task<Result<LearnerResponse>> Handle(GetLearnerQuery request, CancellationToken cancellationToken)
    {
        var learner = await _learnerRepository.GetByIdAsync(request.Id, cancellationToken);

        if (learner is null)
        {
            return Result.Failure<LearnerResponse>(LearnerErrors.NotFound(request.Id));
        }

        var response = learner.Adapt<LearnerResponse>();

        return Result.Success(response);
    }
}
