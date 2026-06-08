using E_Learning.Application.DTOs;
using E_Learning.Application.Helpers.Pagination;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Learners.Queries;

public class GetLearnersQuery : PaginationRequest, IRequest<Result<PagedList<LearnerResponse>>>
{
}
