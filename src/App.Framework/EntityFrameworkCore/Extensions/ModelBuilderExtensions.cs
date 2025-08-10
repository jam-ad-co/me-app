using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Framework.Domain.Entities;

namespace App.Framework.EntityFrameworkCore.Extensions
{
    public static class ModelBuilderExtensions
    {
        public static void ApplyVersionableEntitiesConfiguration(this ModelBuilder modelBuilder)
        {
            var entityTypes = modelBuilder.Model
                .GetEntityTypes()
                .Where(e => typeof(IHaveVersion).IsAssignableFrom(e.ClrType) && e.ClrType != typeof(IHaveVersion));

            foreach (var entityType in entityTypes)
            {
                ConfigureVersionableProperties(modelBuilder.Entity(entityType.ClrType));
            }
        }

        private static void ConfigureVersionableProperties(EntityTypeBuilder entityBuilder)
        {
            entityBuilder.Property(nameof(IHaveVersion.Version))
                .IsRequired()
                .IsConcurrencyToken();
        }
    }
}
