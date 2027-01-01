using Domain.Interfaces.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Infrastructure.Data.Interceptors;

internal sealed class SoftDeletableInterceptor(TimeProvider timeProvider) : SaveChangesInterceptor
{
    private readonly TimeProvider _timeProvider = timeProvider;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
            SetSoftDeleteableData(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
            SetSoftDeleteableData(eventData.Context);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void SetSoftDeleteableData(DbContext context)
    {
        var utcNow = _timeProvider.GetUtcNow();

        foreach (var entry in context.ChangeTracker.Entries<ISoftDeletableEntity>())
        {
            if (entry.State != EntityState.Deleted)
                continue;

            if (entry.Entity.IsDeleted)
            {
                entry.State = EntityState.Unchanged;
                continue;
            }

            entry.Entity.Delete(utcNow);
            entry.State = EntityState.Unchanged;

            // For resolve error related to owned entries;

            var ownedEntries = context.Entry(entry.Entity)
            .References
            .Where(reference => reference.TargetEntry?.Metadata.IsOwned() == true);

            foreach (var reference in ownedEntries)
            {
                if (reference.TargetEntry!.State == EntityState.Deleted)
                {
                    reference.TargetEntry.State = EntityState.Unchanged;
                }
            }

            entry.Property(nameof(ISoftDeletableEntity.IsDeleted))
                .IsModified = true;

            entry.Property(nameof(ISoftDeletableEntity.DeletedAtUtc))
                .IsModified = true;

            entry.Property(nameof(ISoftDeletableEntity.RestoredAtUtc))
                .IsModified = true;
        }
    }
}
