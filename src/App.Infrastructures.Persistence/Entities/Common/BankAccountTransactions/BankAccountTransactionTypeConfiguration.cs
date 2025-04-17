using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.BankAccountTransactions;
using App.Core.Domain.Common.FinancialPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.BankAccountTransactions
{
    internal class BankAccountTransactionTypeConfiguration : IEntityTypeConfiguration<BankAccountTransaction>
    {
        public void Configure(EntityTypeBuilder<BankAccountTransaction> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.BankAccountTransactions), Schemas.Common,
                tb => tb.UseSqlOutputClause(false));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.BankAccountId)
                .IsRequired();

            builder.Property(x => x.Date)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(BankAccountTransaction.DescriptionMaxLength);

            builder.Property(x => x.IncreaseAmount)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.Property(x => x.DecreaseAmount)
                .IsRequired()
                .HasPrecision(19, 4);

            builder.Property(x => x.Type)
                .IsRequired();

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

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<BankAccount>()
                .WithMany()
                .HasForeignKey(x => x.BankAccountId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.ReferenceId, x.Type })
                .IsUnique()
                .HasDatabaseName("UIX_BankAccountTransactions_Type_Reference");
        }
    }

}
