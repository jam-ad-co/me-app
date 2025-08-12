using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.Poses;
using App.Core.Domain.Treasury.Receipts;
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

            builder.OwnsMany(x => x.CashLines, cashLine =>
            {
                cashLine.ToTable(nameof(ApplicationDbContext.ReceiptCashLines), Schemas.Treasury);

                cashLine.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptCashLines_Receipts_ReceiptId");

                cashLine.HasKey(x => x.Id);

                cashLine.Property(x => x.CashDeskId)
                    .IsRequired();

                cashLine.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                cashLine.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCashLine.DescriptionMaxLength);

                cashLine.HasOne<CashDesk>()
                    .WithMany()
                    .HasForeignKey(x => x.CashDeskId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCashLines_CashDesks_CashDeskId");
            });

            builder.OwnsMany(x => x.PosLines, posLine =>
            {
                posLine.ToTable(nameof(ApplicationDbContext.ReceiptPosLines), Schemas.Treasury);

                posLine.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptPosLines_Receipts_ReceiptId");

                posLine.HasKey(x => x.Id);

                posLine.Property(x => x.PosId)
                    .IsRequired();

                posLine.Property(x => x.IssueDate)
                    .IsRequired()
                    .HasColumnType("date")
                    .HasConversion(
                        date => date.ToDateTime(TimeOnly.MinValue),
                        dateTime => DateOnly.FromDateTime(dateTime));

                posLine.Property(x => x.ReferenceNumber)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptPosLine.ReferenceNumberMaxLength);

                posLine.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                posLine.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptPosLine.DescriptionMaxLength);

                posLine.HasOne<Pos>()
                    .WithMany()
                    .HasForeignKey(x => x.PosId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptPosLines_Poses_PosId");
            });

            builder.OwnsMany(x => x.BankTransferLines, bankTransferLine =>
            {
                bankTransferLine.ToTable(nameof(ApplicationDbContext.ReceiptBankTransferLines), Schemas.Treasury);

                bankTransferLine.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptBankTransferLines_Receipts_ReceiptId");

                bankTransferLine.HasKey(x => x.Id);

                bankTransferLine.Property(x => x.BankAccountId)
                    .IsRequired();

                bankTransferLine.Property(x => x.IssueDate)
                    .IsRequired()
                    .HasColumnType("date")
                    .HasConversion(
                        date => date.ToDateTime(TimeOnly.MinValue),
                        dateTime => DateOnly.FromDateTime(dateTime));

                bankTransferLine.Property(x => x.ReferenceNumber)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptBankTransferLine.ReferenceNumberMaxLength);

                bankTransferLine.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                bankTransferLine.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptBankTransferLine.DescriptionMaxLength);

                bankTransferLine.HasOne<BankAccount>()
                    .WithMany()
                    .HasForeignKey(x => x.BankAccountId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptBankTransferLines_BankAccounts_BankAccountId");
            });

            builder.OwnsMany(x => x.DiscountLines, bankTransferLine =>
            {
                bankTransferLine.ToTable(nameof(ApplicationDbContext.ReceiptDiscountLines), Schemas.Treasury);

                bankTransferLine.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptDiscountLines_Receipts_ReceiptId");

                bankTransferLine.HasKey(x => x.Id);

                bankTransferLine.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                bankTransferLine.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptBankTransferLine.DescriptionMaxLength);
            });
        }
    }
}
