using App.Shared.ApplicationsServices;
using App.Shared.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace App.Infrastructures.Persistence.Interceptors
{
    public class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly ApplicationRequestContext applicationRequestContext;

        public AuditableEntitySaveChangesInterceptor(ApplicationRequestContext applicationRequestContext)
        {
            this.applicationRequestContext = applicationRequestContext;
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            UpdateAuditFields(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            UpdateAuditFields(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void UpdateAuditFields(DbContext context)
        {
            if (context == null) return;

            var entries = context.ChangeTracker.Entries<IAuditableEntity>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                var now = DateTime.Now;
                var userId = applicationRequestContext.UserId;

                if (entry.State == EntityState.Added)
                {
                    entry.Property(nameof(entry.Entity.CreatedBy)).CurrentValue = userId;
                    entry.Property(nameof(entry.Entity.CreatedAt)).CurrentValue = now;
                }

                entry.Property(nameof(entry.Entity.ModifiedBy)).CurrentValue = userId;
                entry.Property(nameof(entry.Entity.ModifiedAt)).CurrentValue = now;
            }
        }
    }
}
