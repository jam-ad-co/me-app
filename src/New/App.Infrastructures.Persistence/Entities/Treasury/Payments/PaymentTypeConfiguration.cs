using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Treasury.PayableChecks;
using App.Core.Domain.Treasury.Payments;
using App.Core.Domain.Treasury.Payments.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Treasury.Payments
{
    internal class PaymentTypeConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable(nameof(WriteDbContext.Payments), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.SecondaryNumber)
                .IsRequired(false)
                .IsUnicode()
                .HasMaxLength(Payment.SecondaryNumberMaxLength);

            builder.Property(x => x.DetailAccountId)
                .IsRequired();

            builder.Property(x => x.IssueDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.Property(x => x.TotalAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.Description)
                .IsRequired(false)
                .IsUnicode()
                .HasMaxLength(Payment.DescriptionMaxLength);

            builder.Property(x => x.IssuerSystem)
                .IsRequired();

            builder.Property(x => x.Type)
                .IsRequired()
                .HasColumnType(ColumnTypes.Enum)
                .HasConversion(type => type.Id, type => PaymentType.FromId(type));

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Payments_FiscalPeriods_FiscalPeriodId");

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.DetailAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Payments_DetailAccounts_DetailAccountId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_Payments_FiscalPeriodId_Number");

            builder.HasIndex(x => new { x.DetailAccountId })
                .HasDatabaseName("IX_Payments_DetailAccountId");

            builder.OwnsMany(x => x.Checks, check =>
            {
                check.ToTable(nameof(WriteDbContext.PaymentChecks), Schemas.Treasury);

                check.WithOwner()
                    .HasForeignKey(x => x.PaymentId)
                    .HasConstraintName("FK_PaymentChecks_Payments_PaymentId");

                check.HasKey(x => x.Id);

                check.Property(x => x.PayableCheckId)
                    .IsRequired();

                check.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                check.HasOne<PayableCheck>()
                    .WithMany()
                    .HasForeignKey(x => x.PayableCheckId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PaymentChecks_PayableChecks_PayableCheckId");

                check.HasIndex(x => x.PayableCheckId)
                    .HasDatabaseName($"IX_PaymentChecks_PayableCheckId");
            });

            builder.OwnsMany(x => x.Cashes, cash => 
            {
                cash.ToTable(nameof(WriteDbContext.PaymentCashes), Schemas.Treasury);

                cash.WithOwner()
                    .HasForeignKey(x => x.PaymentId)
                    .HasConstraintName("FK_PaymentCashes_Payments_PaymentId");

                cash.HasKey(x => x.Id);

                cash.Property(x => x.CashDeskId)
                    .IsRequired();

                cash.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                cash.Property(x => x.Description)
                    .IsRequired(false)
                    .HasMaxLength(PaymentCash.DescriptionMaxLenght);

                cash.HasOne<CashDesk>()
                    .WithMany()
                    .HasForeignKey(x => x.CashDeskId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PaymentCashes_CashDesks_CashDeskId");

                cash.HasIndex(x => x.CashDeskId)
                    .HasDatabaseName($"IX_PaymentCashes_CashDeskId");
            });

            builder.OwnsMany(x => x.BankTransfers, bankTransfer =>
            {
                bankTransfer.ToTable(nameof(WriteDbContext.PaymentBankTransfers), Schemas.Treasury);

                bankTransfer.WithOwner()
                    .HasForeignKey(x => x.PaymentId)
                    .HasConstraintName("FK_PaymentBankTransfers_Payments_PaymentId");

                bankTransfer.HasKey(x => x.Id);

                bankTransfer.Property(x => x.BankAccountId)
                    .IsRequired();

                bankTransfer.Property(x => x.ReferenceNumber)
                    .IsRequired(true)
                    .HasMaxLength(PaymentBankTransfer.ReferenceNumberMaxLenght);

                bankTransfer.Property(x => x.IssueDate)
                    .IsRequired()
                    .HasConversion<DateOnly>();

                bankTransfer.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                bankTransfer.Property(x => x.Description)
                    .IsRequired(false)
                    .HasMaxLength(PaymentBankTransfer.DescriptionMaxLenght);

                bankTransfer.HasOne<BankAccount>()
                    .WithMany()
                    .HasForeignKey(x => x.BankAccountId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PaymentBankTransfers_BankAccounts_BankAccountId");

                bankTransfer.HasIndex(x => x.BankAccountId)
                    .HasDatabaseName($"IX_PaymentBankTransfers_BankAccountId");
            });
        }
    }
}
