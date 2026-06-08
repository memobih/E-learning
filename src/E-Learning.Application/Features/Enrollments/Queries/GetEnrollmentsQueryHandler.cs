using E_Learning.Application.DTOs;
using E_Learning.Application.Helpers.Pagination;
using E_Learning.Domain.Repositories;
using E_Learning.Domain.Shared;
using Mapster;
using MediatR;

namespace E_Learning.Application.Features.Enrollments.Queries;

internal sealed class GetEnrollmentsQueryHandler : IRequestHandler<GetEnrollmentsQuery, Result<PagedList<EnrollmentResponse>>>
{
    private readonly IEnrollmentRepository _enrollmentRepository;

    public GetEnrollmentsQueryHandler(IEnrollmentRepository enrollmentRepository)
    {
        _enrollmentRepository = enrollmentRepository;
    }

    public async Task<Result<PagedList<EnrollmentResponse>>> Handle(GetEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _enrollmentRepository.GetFilteredAsync(
            request.LearnerId,
            request.CourseId,
            request.Status,
            request.FromDate,
            request.ToDate,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var responses = items.Adapt<List<EnrollmentResponse>>();

        var pagedList = new PagedList<EnrollmentResponse>(responses, totalCount, request.PageNumber, request.PageSize);

        return Result.Success(pagedList);
    }
}
