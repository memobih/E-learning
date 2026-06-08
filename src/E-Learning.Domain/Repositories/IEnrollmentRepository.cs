using E_Learning.Domain.Entities;

namespace E_Learning.Domain.Repositories;

public interface IEnrollmentRepository : IRepository<Enrollment>
{
    Task<bool> HasActiveEnrollmentAsync(Guid learnerId, Guid courseId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Enrollment> Items, int TotalCount)> GetFilteredAsync(
        Guid? learnerId,
        Guid? courseId,
        int? status,
        DateTime? fromDate,
        DateTime? toDate,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
