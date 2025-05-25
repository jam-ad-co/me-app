using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.FinancialPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.BankAccounts
{
    internal class BankAccountSummeryTypeConfiguration : IEntityTypeConfiguration<BankAccountSummary>
    {
        public void Configure(EntityTypeBuilder<BankAccountSummary> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.BankAccountSummaries), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired();

            builder.Property(x => x.BankId)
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
