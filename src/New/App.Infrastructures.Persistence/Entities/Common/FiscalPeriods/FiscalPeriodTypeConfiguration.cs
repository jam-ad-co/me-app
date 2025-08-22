using App.Core.Domain.Common.FiscalPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.FiscalPeriods
{
    internal class FiscalPeriodTypeConfiguration : IEntityTypeConfiguration<FiscalPeriod>
    {
        public void Configure(EntityTypeBuilder<FiscalPeriod> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.FiscalPeriods), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(FiscalPeriod.TitleMaxLength);

            builder.Property(x => x.FromDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.ToDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.Status)
                .IsRequired();

            builder.Property(x => x.IsOpening)
                .IsRequired();

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_FiscalPeriod_Title");
        }
    }
}
