using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.Poses;
using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Treasury.ReceivableCheques;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Treasury.Receipts
{
    public class ReceiptTypeConfiguration : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Receipts), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.SecondaryNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Receipt.SecondaryNumberMaxLength);

            builder.Property(x => x.PartyId)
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
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Receipt.DescriptionMaxLength);

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Receipts_FiscalPeriods_FiscalPeriodId");

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Receipts_Parties_PartyId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_Receipts_FiscalPeriodId_Number");

            builder.HasIndex(x => new { x.PartyId })
                .HasDatabaseName("IX_Receipts_PartyId");

            builder.OwnsMany(x => x.Cashes, cash =>
            {
                cash.ToTable(nameof(ApplicationDbContext.ReceiptCashes), Schemas.Treasury);

                cash.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptCashes_Receipts_ReceiptId");

                cash.HasKey(x => x.Id);

                cash.Property(x => x.CashDeskId)
                    .IsRequired();

                cash.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                cash.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCash.DescriptionMaxLength);

                cash.HasOne<CashDesk>()
                    .WithMany()
                    .HasForeignKey(x => x.CashDeskId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCashes_CashDesks_CashDeskId");

                cash.HasIndex(x => x.CashDeskId)
                    .HasDatabaseName("IX_ReceiptCashes_CashDeskId");
            });

            builder.OwnsMany(x => x.PosTransactions, posTransaction =>
            {
                posTransaction.ToTable(nameof(ApplicationDbContext.ReceiptPosTransactions), Schemas.Treasury);

                posTransaction.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptPosTransactions_Receipts_ReceiptId");

                posTransaction.HasKey(x => x.Id);

                posTransaction.Property(x => x.PosId)
                    .IsRequired();

                posTransaction.Property(x => x.IssueDate)
                    .IsRequired()
                    .HasColumnType("date")
                    .HasConversion(
                        date => date.ToDateTime(TimeOnly.MinValue),
                        dateTime => DateOnly.FromDateTime(dateTime));

                posTransaction.Property(x => x.ReferenceNumber)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptPosTransaction.ReferenceNumberMaxLength);

                posTransaction.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                posTransaction.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptPosTransaction.DescriptionMaxLength);

                posTransaction.HasOne<Pos>()
                    .WithMany()
                    .HasForeignKey(x => x.PosId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptPosTransactions_Poses_PosId");

                posTransaction.HasIndex(x => x.PosId)
                    .HasDatabaseName("IX_ReceiptPosTransactions_PosId");
            });

            builder.OwnsMany(x => x.BankTransfers, bankTransfer =>
            {
                bankTransfer.ToTable(nameof(ApplicationDbContext.ReceiptBankTransfers), Schemas.Treasury);

                bankTransfer.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptBankTransfers_Receipts_ReceiptId");

                bankTransfer.HasKey(x => x.Id);

                bankTransfer.Property(x => x.BankAccountId)
                    .IsRequired();

                bankTransfer.Property(x => x.IssueDate)
                    .IsRequired()
                    .HasColumnType("date")
                    .HasConversion(
                        date => date.ToDateTime(TimeOnly.MinValue),
                        dateTime => DateOnly.FromDateTime(dateTime));

                bankTransfer.Property(x => x.ReferenceNumber)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptBankTransfer.ReferenceNumberMaxLength);

                bankTransfer.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                bankTransfer.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptBankTransfer.DescriptionMaxLength);

                bankTransfer.HasOne<BankAccount>()
                    .WithMany()
                    .HasForeignKey(x => x.BankAccountId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptBankTransfers_BankAccounts_BankAccountId");

                bankTransfer.HasIndex(x => x.BankAccountId)
                    .HasDatabaseName("IX_ReceiptBankTransfers_BankAccountId");
            });

            builder.OwnsMany(x => x.Discounts, discount =>
            {
                discount.ToTable(nameof(ApplicationDbContext.ReceiptDiscounts), Schemas.Treasury);

                discount.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptDiscounts_Receipts_ReceiptId");

                discount.HasKey(x => x.Id);

                discount.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                discount.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptBankTransfer.DescriptionMaxLength);
            });

            builder.OwnsMany(x => x.Cheques, cheque =>
            {
                cheque.ToTable(nameof(ApplicationDbContext.ReceiptCheques), Schemas.Treasury);

                cheque.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptCheques_Receipts_ReceiptId");

                cheque.HasKey(x => x.Id);

                cheque.Property(x => x.ReceivableChequeId)
                    .IsRequired();

                cheque.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                cheque.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCheque.DescriptionMaxLength);

                cheque.HasOne<ReceivableCheque>()
                    .WithMany()
                    .HasForeignKey(x => x.ReceivableChequeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCheques_ReceivableCheques_ReceivableChequeId");

                cheque.HasIndex(x => x.ReceivableChequeId)
                    .HasDatabaseName("IX_ReceiptCheques_ReceivableChequeId");
            });
        }
    }
}
