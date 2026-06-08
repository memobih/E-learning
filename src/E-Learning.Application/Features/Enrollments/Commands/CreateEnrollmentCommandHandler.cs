using E_Learning.Domain.Entities;
using E_Learning.Domain.Enums;
using E_Learning.Domain.Errors;
using E_Learning.Domain.Repositories;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Enrollments.Commands;

internal sealed class CreateEnrollmentCommandHandler : IRequestHandler<CreateEnrollmentCommand, Result<Guid>>
{
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ILearnerRepository _learnerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEnrollmentCommandHandler(
        IEnrollmentRepository enrollmentRepository,
        ICourseRepository courseRepository,
        ILearnerRepository learnerRepository,
        IUnitOfWork unitOfWork)
    {
        _enrollmentRepository = enrollmentRepository;
        _courseRepository = courseRepository;
        _learnerRepository = learnerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var learnerExists = await _learnerRepository.GetByIdAsync(request.LearnerId, cancellationToken);
        if (learnerExists is null)
        {
            return Result.Failure<Guid>(LearnerErrors.NotFound(request.LearnerId));
        }

        var course = await _courseRepository.GetByIdAsync(request.CourseId, cancellationToken);
        if (course is null)
        {
            return Result.Failure<Guid>(CourseErrors.NotFound(request.CourseId));
        }

        if (!course.IsActive)
        {
            return Result.Failure<Guid>(EnrollmentErrors.CourseInactive);
        }

        var alreadyEnrolled = await _enrollmentRepository.HasActiveEnrollmentAsync(request.LearnerId, request.CourseId, cancellationToken);
        if (alreadyEnrolled)
        {
            return Result.Failure<Guid>(EnrollmentErrors.AlreadyEnrolled);
        }

        var enrollment = new Enrollment
        {
            Id = Guid.NewGuid(),
            LearnerId = request.LearnerId,
            CourseId = request.CourseId,
            EnrollmentDate = DateTime.UtcNow,
            Status = course.RequiresApproval ? EnrollmentStatus.PendingApproval : EnrollmentStatus.Approved
        };

        _enrollmentRepository.Add(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(enrollment.Id);
    }
}
