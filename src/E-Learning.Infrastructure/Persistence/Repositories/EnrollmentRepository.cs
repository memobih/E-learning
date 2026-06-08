using E_Learning.Domain.Entities;
using E_Learning.Domain.Enums;
using E_Learning.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace E_Learning.Infrastructure.Persistence.Repositories;

public class EnrollmentRepository : Repository<Enrollment>, IEnrollmentRepository
{
    public EnrollmentRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<bool> HasActiveEnrollmentAsync(Guid learnerId, Guid courseId, CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(e => 
            e.LearnerId == learnerId && 
            e.CourseId == courseId && 
            e.Status != EnrollmentStatus.Rejected && 
            e.Status != EnrollmentStatus.Cancelled, cancellationToken);
    }

    public async Task<(IReadOnlyList<Enrollment> Items, int TotalCount)> GetFilteredAsync(
        Guid? learnerId, Guid? courseId, int? status, DateTime? fromDate, DateTime? toDate, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(e => e.Learner)
            .Include(e => e.Course)
            .AsNoTracking();

        if (learnerId.HasValue)
            query = query.Where(e => e.LearnerId == learnerId);

        if (courseId.HasValue)
            query = query.Where(e => e.CourseId == courseId);

        if (status.HasValue && Enum.IsDefined(typeof(EnrollmentStatus), status.Value))
        {
            query = query.Where(e => e.Status == (EnrollmentStatus)status.Value);
        }

        if (fromDate.HasValue)
            query = query.Where(e => e.EnrollmentDate >= fromDate);

        if (toDate.HasValue)
            query = query.Where(e => e.EnrollmentDate <= toDate);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(e => e.EnrollmentDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
