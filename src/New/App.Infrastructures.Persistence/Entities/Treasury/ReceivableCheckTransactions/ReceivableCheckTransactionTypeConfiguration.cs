using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Treasury.ReceivableCheckBankings;
using App.Core.Domain.Treasury.ReceivableChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Treasury.ReceivableCheckTransactions
{
    public class ReceivableCheckTransactionTypeConfiguration : IEntityTypeConfiguration<ReceivableCheckTransaction>
    {
        public void Configure(EntityTypeBuilder<ReceivableCheckTransaction> builder)
        {
            builder.ToTable(nameof(WriteDbContext.ReceivableCheckTransactions), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.SecondaryNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheckTransaction.SecondaryNumberMaxLength);

            builder.Property(x => x.ReceivableCheckId)
                .IsRequired();

            builder.Property(x => x.DebtorNodeId)
                .IsRequired();

            builder.Property(x => x.CreditorNodeId)
                .IsRequired();

            builder.Property(x => x.IssueDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.Description)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ReceivableCheckTransaction.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.HasOne<ReceivableCheck>()
                .WithMany()
                .HasForeignKey(x => x.ReceivableCheckId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ReceivableCheckTransactions_ReceivableChecks_ReceivableCheckId");

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.DebtorNodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ReceivableCheckTransactions_Nodes_DebtorNodeId");

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.CreditorNodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ReceivableCheckTransactions_Nodes_CreditorNodeId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ReceivableCheckTransactions_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .HasDatabaseName("UIX_ReceivableCheckTransactions_FiscalPeriodId_Number");

            builder.HasIndex(x => x.ReceivableCheckId)
                .HasDatabaseName("IX_ReceivableCheckTransactions_ReceivableCheckId");

            builder.HasIndex(x => x.DebtorNodeId)
                .HasDatabaseName("IX_ReceivableCheckTransactions_DebtorNodeId");

            builder.HasIndex(x => x.CreditorNodeId)
                .HasDatabaseName("IX_ReceivableCheckTransactions_CreditorNodeId");
        }
    }
}
