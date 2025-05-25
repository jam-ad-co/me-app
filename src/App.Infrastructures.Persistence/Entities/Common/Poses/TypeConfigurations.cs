using App.Core.Domain.Common.Poses;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.FinancialPeriods;

namespace App.Infrastructures.Persistence.Entities.Common.Poses
{
    internal class TypeConfigurations : IEntityTypeConfiguration<Pos>
    {
        public void Configure(EntityTypeBuilder<Pos> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Poses), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Pos.CodeMaxLength);

            builder.Property(x => x.TerminalNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Pos.TerminalNumberMaxLenght);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.BankAccountId)
                .IsRequired();

            builder.Property(x => x.DetailedAccountId)
                .IsRequired();

            builder.HasOne<BankAccount>()
                .WithMany()
                .HasForeignKey(x => x.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Poses_BankAccountId");

            builder.HasMany(x => x.Openings)
                .WithOne()
                .HasForeignKey(x => x.PosId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PosOpenings_PosId");

            builder.HasMany(x => x.Summaries)
                .WithOne()
                .HasForeignKey(x => x.PosId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PosSummaries_PosId");

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_Poses_Code");

            builder.HasIndex(x => x.TerminalNumber)
                .IsUnique()
                .HasDatabaseName("UIX_Poses_TerminalNumber");
        }
    }

    internal class PosOpeningTypeConfiguration : IEntityTypeConfiguration<PosOpening>
    {
        public void Configure(EntityTypeBuilder<PosOpening> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.PosOpenings), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired();

            builder.Property(x => x.PosId)
                .IsRequired();

            builder.Property(x => x.FinancialPeriodId)
                .IsRequired();

            builder.Property(x => x.OpeningBalance)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.OpeningDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.IsFeedFromClosingOperation)
                .IsRequired();

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    internal class PosSummeryTypeConfiguration : IEntityTypeConfiguration<PosSummery>
    {
        public void Configure(EntityTypeBuilder<PosSummery> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.PosSummaries), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired();

            builder.Property(x => x.PosId)
                .IsRequired();

            builder.Property(x => x.FinancialPeriodId)
                .IsRequired();

            builder.Property(x => x.TotalDebits)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.TotalCredits)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
