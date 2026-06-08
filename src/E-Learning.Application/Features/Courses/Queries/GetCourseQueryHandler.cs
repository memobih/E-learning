using E_Learning.Application.DTOs;
using E_Learning.Domain.Errors;
using E_Learning.Domain.Repositories;
using E_Learning.Domain.Shared;
using Mapster;
using MediatR;

namespace E_Learning.Application.Features.Courses.Queries;

internal sealed class GetCourseQueryHandler : IRequestHandler<GetCourseQuery, Result<CourseResponse>>
{
    private readonly ICourseRepository _courseRepository;

    public GetCourseQueryHandler(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<Result<CourseResponse>> Handle(GetCourseQuery request, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetByIdAsync(request.Id, cancellationToken);

        if (course is null)
        {
            return Result.Failure<CourseResponse>(CourseErrors.NotFound(request.Id));
        }

        var response = course.Adapt<CourseResponse>();

        return Result.Success(response);
    }
}
