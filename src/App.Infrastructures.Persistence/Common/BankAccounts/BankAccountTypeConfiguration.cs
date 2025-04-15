using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.BankAccounts;
using App.Framework.EntityFrameworkCore.ValueGenerators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Common.BankAccounts
{
    internal class BankAccountTypeConfiguration : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.BankAccounts), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(BankAccount.CodeMaxLength);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(BankAccount.TitleMaxLength);

            builder.Property(x => x.BankName)
                .IsRequired()
                .HasMaxLength(BankAccount.BankNameMaxLength);

            builder.Property(x => x.BranchName)
                .IsRequired()
                .HasMaxLength(BankAccount.BankNameMaxLength);

            builder.Property(x => x.BranchCode)
                .IsRequired()
                .HasMaxLength(BankAccount.BranchCodeMaxLength);

            builder.Property(x => x.Type)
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

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.OpeningBalance)
                .IsRequired()
                .HasColumnType("decimal(19,4)");

            builder.Property(x => x.Balance)
                .IsRequired()
                .HasColumnType("decimal(19,4)")
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

            builder.Property(x => x.Version)
                .IsRequired()
                .IsConcurrencyToken()
                .HasValueGenerator<NumberVersionValueGenerator>();

            builder.HasOne<DetailedAccount>()
                .WithMany()
                .HasForeignKey(x => x.DetailedAccountId);

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_BankAccounts_Code");

        }
    }
}
