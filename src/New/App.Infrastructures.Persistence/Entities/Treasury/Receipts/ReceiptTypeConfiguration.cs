using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Common.Parties;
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

            builder.OwnsMany(x => x.CasheItems, cashItem =>
            {
                cashItem.ToTable(nameof(ApplicationDbContext.ReceiptCashItems), Schemas.Treasury);

                cashItem.WithOwner()
                    .HasForeignKey(x => x.ReceiptId)
                    .HasConstraintName("FK_ReceiptCasheItems_Receipts_ReceiptId");

                cashItem.HasKey(x => x.Id);

                cashItem.Property(x => x.CashDeskId)
                    .IsRequired();

                cashItem.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                cashItem.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ReceiptCashItem.DescriptionMaxLength);

                cashItem.HasOne<CashDesk>()
                    .WithMany()
                    .HasForeignKey(x => x.CashDeskId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReceiptCasheItems_CashDesks_CashDeskId");
            });
        }
    }
}
