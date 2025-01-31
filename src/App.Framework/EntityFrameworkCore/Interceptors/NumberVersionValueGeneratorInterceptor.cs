using App.Framework.Domain.Entities;
using App.Framework.EntityFrameworkCore.ValueGenerators;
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
                if (property != null)
                {
                    property.CurrentValue = new NumberVersionValueGenerator().Next(entry);
                }
            }
        }
    }
}
