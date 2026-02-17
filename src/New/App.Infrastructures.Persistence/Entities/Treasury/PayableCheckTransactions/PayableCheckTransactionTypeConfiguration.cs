using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Treasury.PayableChecks;
using App.Core.Domain.Treasury.PayableCheckTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Treasury.PayableCheckTransactions
{
    public class PayableCheckTransactionTypeConfiguration : IEntityTypeConfiguration<PayableCheckTransaction>
    {
        public void Configure(EntityTypeBuilder<PayableCheckTransaction> builder)
        {
            builder.ToTable(nameof(WriteDbContext.PayableCheckTransactions), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.SecondaryNumber)
                .IsRequired(false)
                .IsUnicode()
                .HasMaxLength(PayableCheckTransaction.SecondaryNumberMaxLength);

            builder.Property(x => x.Type)
                .IsRequired();

            builder.Property(x => x.PayableCheckId)
                .IsRequired();

            builder.Property(x => x.DetailAccountId)
                .IsRequired();

            builder.Property(x => x.IssueDate)
                .IsRequired()
                .HasConversion<DateOnly>();

            builder.Property(x => x.Description)
                .IsRequired(false)
                .IsUnicode()
                .HasMaxLength(PayableCheckTransaction.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.HasOne<PayableCheck>()
                .WithMany()
                .HasForeignKey(x => x.PayableCheckId)
                .HasConstraintName("FK_PayableCheckTransactions_PayableChecks_PayableCheckId");

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.DetailAccountId)
                .HasConstraintName("FK_PayableCheckTransactions_DetailAccounts_DetailAccountId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .HasConstraintName("FK_PayableCheckTransactions_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_PayableCheckTransactions_FiscalPeriodId_Number");

            builder.HasIndex(x => new { x.DetailAccountId, x.IssueDate })
                .HasDatabaseName("UIX_PayableCheckTransactions_DetailAccountId_IssueDate");

            builder.HasIndex(x => new { x.PayableCheckId, x.IssueDate })
                .HasDatabaseName("UIX_PayableCheckTransactions_PayableCheckId_IssueDate");
        }
    }
}
