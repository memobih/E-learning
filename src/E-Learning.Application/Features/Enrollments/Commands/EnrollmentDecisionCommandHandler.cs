using E_Learning.Domain.Enums;
using E_Learning.Domain.Errors;
using E_Learning.Domain.Repositories;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Enrollments.Commands;

internal sealed class EnrollmentDecisionCommandHandler : IRequestHandler<EnrollmentDecisionCommand, Result>
{
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EnrollmentDecisionCommandHandler(IEnrollmentRepository enrollmentRepository, IUnitOfWork unitOfWork)
    {
        _enrollmentRepository = enrollmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(EnrollmentDecisionCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(request.EnrollmentId, cancellationToken);
        if (enrollment is null)
        {
            return Result.Failure(EnrollmentErrors.NotFound);
        }

        if (enrollment.Status != EnrollmentStatus.PendingApproval)
        {
            return Result.Failure(EnrollmentErrors.InvalidStatus);
        }

        if (request.Decision == EnrollmentStatus.Rejected && string.IsNullOrWhiteSpace(request.Reason))
        {
            return Result.Failure(EnrollmentErrors.ReasonRequired);
        }

        enrollment.Status = request.Decision;
        enrollment.DecisionDate = DateTime.UtcNow;
        enrollment.DecisionReason = request.Reason;

        _enrollmentRepository.Update(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
