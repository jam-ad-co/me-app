using App.Core.Domain.Common.Parties;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.FinancialPeriods;

namespace App.Infrastructures.Persistence.Entities.Common.Parties
{
    internal class PartyBalanceSnapshotTypeConfiguration : IEntityTypeConfiguration<PartyBalanceSnapshot>
    {
        public void Configure(EntityTypeBuilder<PartyBalanceSnapshot> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.PartyBalanceSnapshots), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            builder.Property(x => x.PartyId)
                .IsRequired();

            builder.Property(x => x.FinancialPeriodId)
                .IsRequired();

            builder.Property(x => x.TotalDebits)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.Property(x => x.TotalCredits)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId);

            builder.HasIndex(x => new { x.PartyId, x.FinancialPeriodId })
                .IsUnique()
                .HasDatabaseName("UIX_PartyBalanceSnapshots_Party_FinancialPeriod");
        }
    }
}