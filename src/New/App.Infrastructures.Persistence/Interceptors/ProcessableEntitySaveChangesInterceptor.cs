using App.Shared.ApplicationsServices;
using App.Shared.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace App.Infrastructures.Persistence.Interceptors
{
    public class ProcessableEntitySaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly ApplicationRequestContext applicationRequestContext;

        public ProcessableEntitySaveChangesInterceptor(ApplicationRequestContext applicationRequestContext)
        {
            this.applicationRequestContext = applicationRequestContext;
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            ResetProcessedFlag(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            ResetProcessedFlag(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void ResetProcessedFlag(DbContext context)
        {
            if (context == null) return;

            var entries = context.ChangeTracker.Entries<IHaveProcessedFlags>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                entry.Entity.ResetProcessedFlags();
            }
        }
    }
}
