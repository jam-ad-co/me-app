using App.Core.Domain.Common.Parties;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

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
                .HasColumnType("decimal(19, 4)");

            builder.Property(x => x.TotalCredits)
                .IsRequired()
                .HasColumnType("decimal(19, 4)");

            builder.HasIndex(x => new { x.PartyId, x.FinancialPeriodId })
                .IsUnique()
                .HasDatabaseName("UIX_PartyBalanceSnapshots_Party_FinancialPeriod");
        }
    }
}