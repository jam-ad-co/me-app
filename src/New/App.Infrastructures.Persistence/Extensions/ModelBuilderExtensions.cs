using App.Shared.Domain.Entites;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Extensions
{
    public static class ModelBuilderExtensions
    {
        public static void ApplyAuditableEntitiesConfiguration(this ModelBuilder modelBuilder) 
        {
            var entityTypes = modelBuilder.Model
                .GetEntityTypes()
                .Where(e => typeof(IAuditableEntity).IsAssignableFrom(e.ClrType) && e.ClrType != typeof(IAuditableEntity));

            foreach (var entityType in entityTypes) 
            {
                ConfigureAuditableProperties(modelBuilder.Entity(entityType.ClrType));
            }
        }

        private static void ConfigureAuditableProperties(EntityTypeBuilder entityBuilder) 
        {
            entityBuilder.Property(nameof(IAuditableEntity.CreatedBy))
                .IsRequired();

            entityBuilder.Property(nameof(IAuditableEntity.CreatedAt))
                .IsRequired()
                .HasColumnType("datetime2(0)");

            entityBuilder.Property(nameof(IAuditableEntity.ModifiedBy))
                .IsRequired();

            entityBuilder.Property(nameof(IAuditableEntity.ModifiedAt))
                .IsRequired()
                .HasColumnType("datetime2(0)");
        }

        public static void ApplyProccesableEntitiesConfiguration(this ModelBuilder modelBuilder)
        {
            var entityTypes = modelBuilder.Model
                .GetEntityTypes()
                .Where(e => typeof(IHaveProcessedFlags).IsAssignableFrom(e.ClrType) && e.ClrType != typeof(IHaveProcessedFlags));

            foreach (var entityType in entityTypes)
                ConfigureProcessableProperties(modelBuilder.Entity(entityType.ClrType));
        }

        private static void ConfigureProcessableProperties(EntityTypeBuilder entityBuilder)
        {
            entityBuilder.Property(nameof(IHaveProcessedFlags.ProcessedFlags))
                .IsRequired()
                .HasConversion<short>();
        }
    }
}
