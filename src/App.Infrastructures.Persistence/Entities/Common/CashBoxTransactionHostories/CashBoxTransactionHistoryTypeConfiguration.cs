using App.Core.Domain.Common.CashBoxes;
using App.Core.Domain.Common.CashBoxTransactionHistories;
using App.Core.Domain.Common.FinancialPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.CashBoxTransactionHostories
{
    internal class CashBoxTransactionHistoryTypeConfiguration : IEntityTypeConfiguration<CashBoxTransactionHistory>
    {
        public void Configure(EntityTypeBuilder<CashBoxTransactionHistory> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.CashBoxTransactionHistories), Schemas.Common,
                tb => tb.UseSqlOutputClause(false));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.CashBoxId)
                .IsRequired();

            builder.Property(x => x.Date)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(CashBoxTransactionHistory.DescriptionMaxLength);

            builder.Property(x => x.Debit)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.Property(x => x.Credit)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.Property(x => x.Type)
                .IsRequired()
                .HasConversion<byte>();

            builder.Property(x => x.ReferenceId)
                .IsRequired();

            builder.Property(x => x.FinancialPeriodId)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.ModifiedAt)
                .IsRequired();

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<CashBox>()
                .WithMany()
                .HasForeignKey(x => x.CashBoxId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.ReferenceId, x.Type })
                .IsUnique()
                .HasDatabaseName("UIX_CashBoxTransactionHistories_Type_Reference");

            builder.HasIndex(x => new { x.FinancialPeriodId, x.CashBoxId, x.Date })
                 .HasDatabaseName("IX_CashBoxTransactionHistories_FinancialPeriodId_CashBox_Date");
        }
    }
}
