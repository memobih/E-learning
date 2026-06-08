using E_Learning.Application.DTOs;
using E_Learning.Application.Helpers.Pagination;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Enrollments.Queries;

public class GetEnrollmentsQuery : PaginationRequest, IRequest<Result<PagedList<EnrollmentResponse>>>
{
    public Guid? LearnerId { get; set; }
    public Guid? CourseId { get; set; }
    public int? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
