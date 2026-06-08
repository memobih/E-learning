using E_Learning.Domain.Entities;
using E_Learning.Domain.Errors;
using E_Learning.Domain.Repositories;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Features.Learners.Commands;

internal sealed class CreateLearnerCommandHandler : IRequestHandler<CreateLearnerCommand, Result<Guid>>
{
    private readonly ILearnerRepository _learnerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateLearnerCommandHandler(ILearnerRepository learnerRepository, IUnitOfWork unitOfWork)
    {
        _learnerRepository = learnerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateLearnerCommand request, CancellationToken cancellationToken)
    {
        var isNationalIdUnique = !await _learnerRepository.ExistsAsync(x => x.NationalId == request.NationalId, cancellationToken);
        if (!isNationalIdUnique)
        {
            return Result.Failure<Guid>(LearnerErrors.DuplicateNationalId);
        }

        var learner = new Learner
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email,
            NationalId = request.NationalId,
            Department = request.Department,
            CreatedAt = DateTime.UtcNow
        };

        _learnerRepository.Add(learner);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(learner.Id);
    }
}
