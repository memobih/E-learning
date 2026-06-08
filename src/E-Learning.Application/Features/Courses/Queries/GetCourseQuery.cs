using E_Learning.Application.DTOs;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Courses.Queries;

public record GetCourseQuery(Guid Id) : IRequest<Result<CourseResponse>>;
