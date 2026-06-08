using E_Learning.Application.Interfaces;
using E_Learning.Domain.Entities;
using E_Learning.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace E_Learning.Infrastructure.Persistence.Interceptors;

public class AuditInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUser _currentUser;

    public AuditInterceptor(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var dbContext = eventData.Context;
        if (dbContext is null)
        {
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        var entries = dbContext.ChangeTracker.Entries<Enrollment>()
            .Where(e => e.State == EntityState.Modified);

        var auditLogs = new List<AuditLog>();
        var user = _currentUser.Id?.ToString() ?? "System";
        var now = DateTime.UtcNow;

        foreach (var entry in entries)
        {
            var statusProperty = entry.Property(x => x.Status);

            if (statusProperty.IsModified && !Equals(statusProperty.OriginalValue, statusProperty.CurrentValue))
            {
                auditLogs.Add(new AuditLog
                {
                    Id = Guid.NewGuid(),
                    EntityName = nameof(Enrollment),
                    EntityId = entry.Entity.Id.ToString(),
                    Action = "StatusChanged",
                    OldValue = statusProperty.OriginalValue.ToString(),
                    NewValue = statusProperty.CurrentValue.ToString(),
                    PerformedBy = user,
                    PerformedAt = now
                });
            }
        }

        if (auditLogs.Any())
        {
            dbContext.Set<AuditLog>().AddRange(auditLogs);
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
