using App.Framework.Domain.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace App.Framework.EntityFrameworkCore.ValueGenerators
{
    public class NumberVersionValueGenerator : ValueGenerator<int>
    {
        public override bool GeneratesTemporaryValues => false;

        public override int Next(EntityEntry entry)
        {
            var entity = entry.Entity as IHaveNumberVersion;

            if (entity is null)
                return 0;
            else if (entry.State == Microsoft.EntityFrameworkCore.EntityState.Added)
                return 1;
            else if (entry.State == Microsoft.EntityFrameworkCore.EntityState.Modified)
                return entity.Version + 1;
            else
                return entity.Version;
        }
    }
}
