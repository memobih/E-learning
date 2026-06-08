using E_Learning.Application.DTOs;
using E_Learning.Application.Helpers.Pagination;
using E_Learning.Domain.Repositories;
using E_Learning.Domain.Shared;
using Mapster;
using MediatR;

namespace E_Learning.Application.Features.Learners.Queries;

internal sealed class GetLearnersQueryHandler : IRequestHandler<GetLearnersQuery, Result<PagedList<LearnerResponse>>>
{
    private readonly ILearnerRepository _learnerRepository;

    public GetLearnersQueryHandler(ILearnerRepository learnerRepository)
    {
        _learnerRepository = learnerRepository;
    }

    public async Task<Result<PagedList<LearnerResponse>>> Handle(GetLearnersQuery request, CancellationToken cancellationToken)
    {
        var learners = await _learnerRepository.GetAllAsync(cancellationToken);

        var learnerResponses = learners.Adapt<List<LearnerResponse>>();

        var pagedList = learnerResponses.ToPagedList(request.PageNumber, request.PageSize);

        return Result.Success(pagedList);
    }
}
