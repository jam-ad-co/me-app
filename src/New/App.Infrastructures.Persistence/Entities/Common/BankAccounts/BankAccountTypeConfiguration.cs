using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Banks;
using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.FiscalPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.BankAccounts
{
    public class BankAccountTypeConfiguration : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.ToTable(nameof(WriteDbContext.BankAccounts), Schemas.Common);

            //builder.HasKey(x => x.Id);

            //builder.Property(x => x.Id)
            //    .IsRequired()
            //    .ValueGeneratedNever();

            builder.Property(x => x.BankId)
                .IsRequired();

            builder.Property(x => x.BranchName)
                .IsRequired()
                .HasMaxLength(BankAccount.BranchNameMaxLength);

            builder.Property(x => x.BranchCode)
                .IsRequired()
                .HasMaxLength(BankAccount.BranchCodeMaxLength);

            builder.Property(x => x.AccountType)
                .IsRequired()
                .HasMaxLength(BankAccount.TypeMaxLength);

            builder.Property(x => x.AccountNumber)
                .IsRequired()
                .HasMaxLength(BankAccount.AccountNumberMaxLength);

            builder.Property(x => x.CardNumber)
                .HasMaxLength(BankAccount.CardNumberMaxLength);

            builder.Property(x => x.Iban)
                .IsRequired()
                .HasMaxLength(BankAccount.IbanMaxLength);

            builder.Property(x => x.OwnerName)
                .IsRequired()
                .HasMaxLength(BankAccount.OwnerNameMaxLength);

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BankAccounts_DetailAccounts_Id");

            builder.HasOne<Bank>()
                .WithMany()
                .HasForeignKey(x => x.BankId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BankAccouonts_Banks_BankId");

            //builder.HasIndex(x => x.Code)
            //    .IsUnique()
            //    .HasDatabaseName("UIX_BankAccounts_Code");

            //builder.HasIndex(x => x.Title)
            //    .IsUnique()
            //    .HasDatabaseName("UIX_BankAccounts_Title");

            builder.HasIndex(x => x.BankId)
                .HasDatabaseName("IX_BankAccounts_BankId");

            builder.OwnsMany(x => x.Openings, opening =>
            {
                opening.ToTable(nameof(WriteDbContext.BankAccountOpenings), Schemas.Common);

                opening.WithOwner()
                    .HasForeignKey(x => x.BankAccountId)
                    .HasConstraintName("FK_BankAccountOpenings_BankAccounts_BankAccountId");

                opening.HasKey(x => x.Id);

                opening.Property(x => x.Id)
                    .IsRequired();

                opening.Property(x => x.BankAccountId)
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
                    .HasConstraintName("FK_BankAccountOpenings_FiscalPeriods_FiscalPeriodId");

                opening.HasIndex(x => new { x.BankAccountId, x.FiscalPeriodId })
                    .IsUnique()
                    .HasDatabaseName("UIX_BankAccountOpenings_BankAccountId_FiscalPeriodId");

                opening.HasIndex(x => x.FiscalPeriodId)
                    .HasDatabaseName("IX_BankAccountOpenings_FiscalPeriodId");
            });
        }
    }
}
