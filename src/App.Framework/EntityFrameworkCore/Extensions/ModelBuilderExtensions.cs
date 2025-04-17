using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Framework.Domain.Entities;

namespace App.Framework.EntityFrameworkCore.Extensions
{
    public static class ModelBuilderExtensions
    {
        public static void ApplyNumberVersionedEntitiesConfiguration(this ModelBuilder modelBuilder)
        {
            var entityTypes = modelBuilder.Model
                .GetEntityTypes()
                .Where(e => typeof(IHaveNumberVersion).IsAssignableFrom(e.ClrType) && e.ClrType != typeof(IHaveNumberVersion));

            foreach (var entityType in entityTypes)
            {
                ConfigureAuditableProperties(modelBuilder.Entity(entityType.ClrType));
            }
        }

        private static void ConfigureAuditableProperties(EntityTypeBuilder entityBuilder)
        {
            entityBuilder.Property(nameof(IHaveNumberVersion.Version))
                .IsRequired()
                .IsConcurrencyToken();
        }
    }
}
