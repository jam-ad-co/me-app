using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Common.Poses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.Poses
{
    internal class PosTypeConfigurations : IEntityTypeConfiguration<Pos>
    {
        public void Configure(EntityTypeBuilder<Pos> builder)
        {
            builder.ToTable(nameof(WriteDbContext.Poses), Schemas.Common);

            //builder.HasKey(x => x.Id);

            //builder.Property(x => x.Id)
            //    .IsRequired()
            //    .ValueGeneratedNever();

            //builder.Property(x => x.Code)
            //    .IsRequired()
            //    .IsUnicode()
            //    .HasMaxLength(Pos.CodeMaxLength);

            //builder.Property(x => x.Title)
            //    .IsRequired()
            //    .HasMaxLength(Pos.TitleMaxLength);

            builder.Property(x => x.TerminalNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Pos.TerminalNumberMaxLenght);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.BankAccountId)
                .IsRequired();

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Poses_DetailAccounts_Id");

            builder.HasOne<BankAccount>()
                .WithMany()
                .HasForeignKey(x => x.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Poses_BankAccounts_BankAccountId");

            //builder.HasIndex(x => x.Code)
            //    .IsUnique()
            //    .HasDatabaseName("UIX_Poses_Code");

            builder.HasIndex(x => x.TerminalNumber)
                .IsUnique()
                .HasDatabaseName("UIX_Poses_TerminalNumber");

            builder.HasIndex(x => x.BankAccountId)
                .HasDatabaseName("IX_Poses_BankAccountId");

            builder.OwnsMany(x => x.Openings, opening =>
            {
                opening.ToTable(nameof(WriteDbContext.PosOpenings), Schemas.Common);

                opening.WithOwner()
                    .HasForeignKey(x => x.PosId)
                    .HasConstraintName("FK_PosOpenings_Poses_PosId");

                opening.HasKey(x => x.Id);

                opening.Property(x => x.Id)
                    .IsRequired();

                opening.Property(x => x.PosId)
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
                    .HasConstraintName("FK_PosOpenings_FiscalPeriods_FiscalPeriodId");

                opening.HasIndex(x => new { x.PosId, x.FiscalPeriodId })
                    .IsUnique()
                    .HasDatabaseName("UIX_PosOpenings_PosId_FiscalPeriodId");

                opening.HasIndex(x => x.FiscalPeriodId)
                    .HasDatabaseName("IX_PosOpenings_FiscalPeriodId");
            });
        }
    }
}
