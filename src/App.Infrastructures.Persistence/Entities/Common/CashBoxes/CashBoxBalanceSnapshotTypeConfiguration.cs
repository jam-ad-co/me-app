using App.Core.Domain.Common.CashBoxes;
using App.Core.Domain.Common.FinancialPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.CashBoxes
{
    internal class CashBoxBalanceSnapshotTypeConfiguration : IEntityTypeConfiguration<CashBoxSummary>
    {
        public void Configure(EntityTypeBuilder<CashBoxSummary> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.CashBoxSummaries), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired();

            builder.Property(x => x.CashBoxId)
                .IsRequired();

            builder.Property(x => x.FinancialPeriodId)
                .IsRequired();

            builder.Property(x => x.TotalDebits)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.Property(x => x.TotalCredits)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
