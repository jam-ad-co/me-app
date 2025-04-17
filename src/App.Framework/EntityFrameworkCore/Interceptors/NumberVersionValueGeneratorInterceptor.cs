using App.Framework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace App.Framework.EntityFrameworkCore.Interceptors
{
    public class NumberVersionValueGeneratorInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            GenerateValue(eventData);
            return base.SavingChanges(eventData, result);
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            GenerateValue(eventData);
            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void GenerateValue(DbContextEventData eventData)
        {
            foreach (var entry in eventData.Context.ChangeTracker.Entries<IHaveNumberVersion>())
            {
                var property = entry.Property(nameof(IHaveNumberVersion.Version));

                if (entry.State == EntityState.Added)
                    property.CurrentValue = 1;
                else if(entry.State == EntityState.Modified)
                    property.CurrentValue = entry.Entity.Version + 1;
            }
        }
    }
}
