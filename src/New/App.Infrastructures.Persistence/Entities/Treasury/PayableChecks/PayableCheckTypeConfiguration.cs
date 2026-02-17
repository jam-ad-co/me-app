using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Treasury.PayableChecks;
using App.Core.Domain.Treasury.PayableChecks.Statuses;
using App.Core.Domain.Treasury.PayableCheckTransactions;
using App.Core.Domain.Treasury.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Treasury.PayableChecks
{
    public class PayableCheckTypeConfiguration : IEntityTypeConfiguration<PayableCheck>
    {
        public void Configure(EntityTypeBuilder<PayableCheck> builder)
        {
            builder.ToTable(nameof(WriteDbContext.PayableChecks), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(PayableCheck.NumberMaxLength);

            builder.Property(x => x.SecondaryNumber)
                .IsRequired(false)
                .IsUnicode()
                .HasMaxLength(PayableCheck.SecondaryNumberMaxLength);

            builder.Property(x => x.Serial)
                .IsRequired(false)
                .IsUnicode()
                .HasMaxLength(PayableCheck.SerialMaxLength);

            builder.Property(x => x.BankAccountId)
                .IsRequired();

            builder.Property(x => x.PartyId)
                .IsRequired();

            builder.Property(x => x.Amount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.DueDate)
                .IsRequired()
                .HasConversion<DateOnly>();

            builder.Property(x => x.IssueDate)
                .IsRequired()
                .HasConversion<DateOnly>();

            builder.Property(x => x.Status)
                .IsRequired()
                .HasColumnType(ColumnTypes.Enum)
                .HasConversion(status => status.Id,
                    status => PayableCheckStatus.FromId(status));

            builder.Property(x => x.Description)
                .IsRequired(false)
                .HasMaxLength(PayableCheck.DescriptionMaxLength);

            builder.HasOne<BankAccount>()
                .WithMany()
                .HasForeignKey(x => x.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PayableChecks_BankAccounts_BankAccountId");

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PayableChecks_Parties_PartyId");

            builder.HasIndex(x => x.BankAccountId)
                .IsUnique()
                .HasDatabaseName("IX_PayableChecks_BankAccountId");

            builder.HasIndex(x => x.PartyId)
                .IsUnique()
                .HasDatabaseName("IX_PayableChecks_PartyId");

            builder.OwnsMany(x => x.Histories, history =>
            {
                history.ToTable(nameof(WriteDbContext.PayableCheckHistories), Schemas.Treasury);

                history.WithOwner()
                    .HasForeignKey(x => x.PayableCheckId)
                    .HasConstraintName("FK_PayableCheckHistories_PayableCheck_PayableCheckId");

                history.HasKey(x => x.Id);

                history.Property(x => x.Status)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Enum)
                    .HasConversion(status => status.Id, status => PayableCheckStatus.FromId(status));

                history.Property(x => x.PaymentId)
                    .IsRequired(false);

                history.Property(x => x.PayableCheckTransactionId)
                    .IsRequired(false);

                history.HasOne<Payment>()
                    .WithMany()
                    .HasForeignKey(x => x.PaymentId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PayabkeCheckHistories_Payments_PaymentId");

                history.HasOne<PayableCheckTransaction>()
                    .WithMany()
                    .HasForeignKey(x => x.PayableCheckTransactionId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PayabkeCheckHistories_PayableCheckTransactions_PayableCheckTransactionId");

                history.HasIndex(x => x.PayableCheckId)
                    .HasDatabaseName("IX_PayableCheckHistories_PayableChecks_PayableCheckId");

                history.HasIndex(x => x.PaymentId)
                    .HasDatabaseName("IX_PayableCheckHistories_Payments_PaymentId");

                history.HasIndex(x => x.PayableCheckTransactionId)
                    .HasDatabaseName("IX_PayableCheckHistories_PayableCheckTransactions_PayableCheckTransactionId");
            });
        }
    }
}
