using App.Core.Domain.Common.Parties;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Groups;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Common.DetailAccounts;

namespace App.Infrastructures.Persistence.Entities.Common.Parties
{
    internal class PartyTypeConfiguration : IEntityTypeConfiguration<Party>
    {
        public void Configure(EntityTypeBuilder<Party> builder)
        {
            builder.ToTable(nameof(WriteDbContext.Parties), Schemas.Common);

            //builder.HasKey(x => x.Id);

            //builder.Property(x => x.Id)
            //    .IsRequired()
            //    .ValueGeneratedNever();

            //builder.Property(x => x.DisplayName)
            //    .IsRequired()
            //    .IsUnicode()
            //    .HasMaxLength(Party.DisplayNameMaxLength);

            //builder.Property(x => x.Code)
            //    .IsRequired()
            //    .IsUnicode()
            //    .HasMaxLength(Party.CodeMaxLength);

            builder.Property(x => x.GroupId)
                .IsRequired(false);

            builder.Property(x => x.Nature)
                .IsRequired()
                .HasConversion<byte>();

            builder.Property(x => x.NationalIdentityCode)
                .IsUnicode(false)
                .HasMaxLength(Party.NationalIdentityCodeMaxLength);

            builder.Property(x => x.EconomicCode)
                .IsUnicode(false)
                .HasMaxLength(Party.EconomicCodeMaxLength);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Parties_DetailAccounts_Id");

            builder.HasOne<Group>()
                .WithMany()
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Parties_Groups_GroupId");

            builder.HasIndex(x => x.GroupId)
                .HasDatabaseName("IX_Parties_GroupId");

            //builder.HasIndex(x => x.Code)
            //    .IsUnique()
            //    .HasDatabaseName("UIX_Parties_Code");

            builder.OwnsMany(x => x.Openings, opening =>
            {
                opening.ToTable(nameof(WriteDbContext.PartyOpenings), Schemas.Common);

                opening.WithOwner()
                    .HasForeignKey(x => x.PartyId)
                    .HasConstraintName("FK_PartyOpenings_Parties_PartyId");

                opening.HasKey(x => x.Id);

                opening.Property(x => x.Id)
                    .IsRequired();

                opening.Property(x => x.PartyId)
                    .IsRequired();

                opening.Property(x => x.FiscalPeriodId)
                    .IsRequired();

                opening.Property(x => x.Credit)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                opening.Property(x => x.Debit)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                opening.Property(x => x.IsFromClosing)
                    .IsRequired();

                opening.HasOne<FiscalPeriod>()
                    .WithMany()
                    .HasForeignKey(x => x.FiscalPeriodId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PartyOpenings_FiscalPeriods_FiscalPeriodId");

                opening.HasIndex(x => new { x.PartyId, x.FiscalPeriodId })
                    .IsUnique()
                    .HasDatabaseName("UIX_PartyOpenings_PartyId_FiscalPeriodId");

                opening.HasIndex(x => x.FiscalPeriodId)
                    .HasDatabaseName("IX_PartyOpenings_FiscalPeriodId");
            });

        }
    }
}