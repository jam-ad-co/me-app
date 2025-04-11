using App.Core.Domain.BankAccounts.Entities;
using App.Framework.EntityFrameworkCore.ValueGenerators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.BankAccounts
{
    public class BankAccountTypeConfiguration : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.BankAccounts), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(32)
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(64);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(x => x.BankName)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(x => x.BranchName)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(x => x.BranchCode)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(64);

            builder.Property(x => x.Type)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(x => x.AccountNumber)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(64);

            builder.Property(x => x.CardNumber)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(64);

            builder.Property(x => x.Iban)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(64);

            builder.Property(x => x.OwnerName)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.Version)
                .IsRequired()
                .IsConcurrencyToken()
                .HasValueGenerator<NumberVersionValueGenerator>();

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_BankAccounts_Code");
        }
    }
}
