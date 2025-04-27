using App.Core.Domain.Common.Banks;
using App.Core.Domain.Common.FinancialPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.Banks
{
    internal class BankOpeningTypeConfiguration : IEntityTypeConfiguration<BankOpening>
    {
        public void Configure(EntityTypeBuilder<BankOpening> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.BankOpenings), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired();

            builder.Property(x => x.BankId)
                .IsRequired();

            builder.Property(x => x.FinancialPeriodId)
                .IsRequired();

            builder.Property(x => x.OpeningBalance)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.Property(x => x.OpeningDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.IsFeedFromClosingOperation)
                .IsRequired();

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
