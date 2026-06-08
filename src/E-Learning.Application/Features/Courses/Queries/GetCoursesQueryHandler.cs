using E_Learning.Application.DTOs;
using E_Learning.Application.Helpers.Pagination;
using E_Learning.Domain.Repositories;
using E_Learning.Domain.Shared;
using Mapster;
using MediatR;

namespace E_Learning.Application.Features.Courses.Queries;

internal sealed class GetCoursesQueryHandler : IRequestHandler<GetCoursesQuery, Result<PagedList<CourseResponse>>>
{
    private readonly ICourseRepository _courseRepository;

    public GetCoursesQueryHandler(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<Result<PagedList<CourseResponse>>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
    {
        var courses = await _courseRepository.GetAllAsync(cancellationToken);

        var courseResponses = courses.Adapt<List<CourseResponse>>();

        var pagedList = courseResponses.ToPagedList(request.PageNumber, request.PageSize);

        return Result.Success(pagedList);
    }
}
