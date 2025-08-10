using App.Framework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace App.Framework.EntityFrameworkCore.Interceptors
{
    public class VersionableEntitySaveChangesInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            GenerateValue(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            GenerateValue(eventData.Context);
            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void GenerateValue(DbContext context)
        {
            if (context == null) return;

            var entries = context.ChangeTracker.Entries<IHaveVersion>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                entry.Entity.IncrementVersion();
            }
        }
    }
}
