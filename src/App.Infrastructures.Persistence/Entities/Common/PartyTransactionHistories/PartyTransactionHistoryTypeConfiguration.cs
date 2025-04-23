using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.PartyTransactionHistories;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.FinancialPeriods;

namespace App.Infrastructures.Persistence.Entities.Common.PartyTransactionHistories
{
    internal class PartyTransactionHistoryTypeConfiguration : IEntityTypeConfiguration<PartyTransactionHistory>
    {
        public void Configure(EntityTypeBuilder<PartyTransactionHistory> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.PartyTransactionHistories), Schemas.Common,
                tb => tb.UseSqlOutputClause(false));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.PartyId)
                .IsRequired();

            builder.Property(x => x.Date)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.Description)
                .IsUnicode()
                .HasMaxLength(PartyTransactionHistory.DescriptionMaxLength);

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
                .IsRequired()
                .HasColumnType("datetime2(0)");

            builder.Property(x => x.ModifiedAt)
                .IsRequired()
                .HasColumnType("datetime2(0)");

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.Type, x.ReferenceId })
                .IsUnique()
                .HasDatabaseName("UIX_PartyTransactionHistories_Type_ReferenceId");

            builder.HasIndex(x => new {x.FinancialPeriodId, x.PartyId, x.Date })
                .HasDatabaseName("IX_PartyTransactionHistories_FinancialPeriod_Party_Date");
        }
    }
}
