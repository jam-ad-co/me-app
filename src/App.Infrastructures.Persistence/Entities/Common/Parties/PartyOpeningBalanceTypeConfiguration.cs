using App.Core.Domain.Common.Parties;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.FinancialPeriods;

namespace App.Infrastructures.Persistence.Entities.Common.Parties
{
    internal class PartyOpeningBalanceTypeConfiguration : IEntityTypeConfiguration<PartyOpeningBalance>
    {
        public void Configure(EntityTypeBuilder<PartyOpeningBalance> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.PartyOpeningBalances), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            builder.Property(x => x.PartyId)
                .IsRequired();

            builder.Property(x => x.FinancialPeriodId)
                .IsRequired();

            builder.Property(x => x.Debit)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.Property(x => x.Credit)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.Property(x => x.IsFeedFromClosingOperation)
                .IsRequired();

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId);

            builder.HasIndex(x => new { x.PartyId, x.FinancialPeriodId })
                .IsUnique()
                .HasDatabaseName("UIX_PartyOpeningBalances_Party_FinancialPeriod");
        }
    }
}