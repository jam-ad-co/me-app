using App.Core.Domain.FiscalYears.Entities;
using App.Framework.EntityFrameworkCore.ValueGenerators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.FiscalYears
{
    public class FiscalYearTypeConfiguration : IEntityTypeConfiguration<FiscalYear>
    {
        public void Configure(EntityTypeBuilder<FiscalYear> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.FiscalYears), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(256);

            builder.Property(x => x.FromDate)
                .IsRequired()
                .HasColumnType("DATE");

            builder.Property(x => x.ToDate)
                .IsRequired()
                .HasColumnType("DATE");

            builder.Property(x => x.IsDefault)
                .IsRequired();

            builder.Property(x => x.Status)
                .IsRequired();

            builder.Property(x => x.Version)
                .IsRequired()
                .IsConcurrencyToken()
                .HasValueGenerator<NumberVersionValueGenerator>();

            builder.HasIndex(x => new { x.Title })
                .IsUnique()
                .HasDatabaseName("UIX_FiscalYears_Title");
        }
    }
}
