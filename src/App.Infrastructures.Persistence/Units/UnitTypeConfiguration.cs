using App.Core.Domain.Units.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Framework.EntityFrameworkCore.ValueGenerators;

namespace App.Infrastructures.Persistence.Units
{
    internal class UnitTypeConfiguration : IEntityTypeConfiguration<Unit>
    {
        public void Configure(EntityTypeBuilder<Unit> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Units), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(256);

            builder.Property(x => x.Version)
                .IsRequired()
                .IsConcurrencyToken()
                .HasValueGenerator<NumberVersionValueGenerator>();

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_Units_Title");
        }
    }

}
