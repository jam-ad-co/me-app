using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.FiscalPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.CashDesks
{
    public class CashDeskTypeConfiguration : IEntityTypeConfiguration<CashDesk>
    {
        public void Configure(EntityTypeBuilder<CashDesk> builder)
        {
            builder.ToTable(nameof(WriteDbContext.CashDesks), Schemas.Common);

            //builder.HasKey(x => x.Id);

            //builder.Property(x => x.Id)
            //    .IsRequired()
            //    .ValueGeneratedNever();

            //builder.Property(x => x.Code)
            //    .IsRequired()
            //    .IsUnicode(false)
            //    .HasMaxLength(CashDesk.CodeMaxLength);

            //builder.Property(x => x.Title)
            //    .IsRequired()
            //    .IsUnicode()
            //    .HasMaxLength(CashDesk.TitleMaxLength);

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CashDesks_DetailAccounts_Id");

            //builder.HasIndex(x => x.Code)
            //    .IsUnique()
            //    .HasDatabaseName("UIX_CashDesks_Code");

            //builder.HasIndex(x => x.Title)
            //    .IsUnique()
            //    .HasDatabaseName("UIX_CashDesks_Title");

            builder.OwnsMany(x => x.Openings, opening =>
            {
                opening.ToTable(nameof(WriteDbContext.CashDeskOpenings), Schemas.Common);

                opening.WithOwner()
                    .HasForeignKey(x => x.CashDeskId)
                    .HasConstraintName("FK_CashDeskOpenings_CashDesks_CashDeskId");

                opening.HasKey(x => x.Id);

                opening.Property(x => x.Id)
                    .IsRequired();

                opening.Property(x => x.CashDeskId)
                    .IsRequired();

                opening.Property(x => x.FiscalPeriodId)
                    .IsRequired();

                opening.Property(x => x.Balance)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                opening.Property(x => x.IsFromClosing)
                    .IsRequired();

                opening.HasOne<FiscalPeriod>()
                    .WithMany()
                    .HasForeignKey(x => x.FiscalPeriodId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_CashDeskOpenings_FiscalPeriods_FiscalPeriodId");

                opening.HasIndex(x => new { x.CashDeskId, x.FiscalPeriodId })
                    .IsUnique()
                    .HasDatabaseName("UIX_CashDeskOpenings_CashDeskId_FiscalPeriodId");

                opening.HasIndex(x => x.FiscalPeriodId)
                    .HasDatabaseName("IX_CashDeskOpenings_FiscalPeriodId");
            });
        }
    }
}
