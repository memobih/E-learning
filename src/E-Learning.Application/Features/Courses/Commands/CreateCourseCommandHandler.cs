using E_Learning.Domain.Entities;
using E_Learning.Domain.Repositories;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Courses.Commands;

internal sealed class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, Result<Guid>>
{
    private readonly ICourseRepository _courseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCourseCommandHandler(ICourseRepository courseRepository, IUnitOfWork unitOfWork)
    {
        _courseRepository = courseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = new Course
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            DurationHours = request.DurationHours,
            RequiresApproval = request.RequiresApproval,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _courseRepository.Add(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(course.Id);
    }
}
