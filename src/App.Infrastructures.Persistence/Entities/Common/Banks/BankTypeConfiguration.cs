using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.Banks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.Banks
{
    internal class BankTypeConfiguration : IEntityTypeConfiguration<Bank>
    {
        public void Configure(EntityTypeBuilder<Bank> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Banks), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(Bank.CodeMaxLength);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(Bank.TitleMaxLength);

            builder.Property(x => x.BankName)
                .IsRequired()
                .HasMaxLength(Bank.BankNameMaxLength);

            builder.Property(x => x.BranchName)
                .IsRequired()
                .HasMaxLength(Bank.BankNameMaxLength);

            builder.Property(x => x.BranchCode)
                .IsRequired()
                .HasMaxLength(Bank.BranchCodeMaxLength);

            builder.Property(x => x.Type)
                .IsRequired()
                .HasMaxLength(Bank.TypeMaxLength);

            builder.Property(x => x.AccountNumber)
                .IsRequired()
                .HasMaxLength(Bank.AccountNumberMaxLength);

            builder.Property(x => x.CardNumber)
                .HasMaxLength(Bank.CardNumberMaxLength);

            builder.Property(x => x.Iban)
                .IsRequired()
                .HasMaxLength(Bank.IbanMaxLength);

            builder.Property(x => x.OwnerName)
                .IsRequired()
                .HasMaxLength(Bank.OwnerNameMaxLength);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasOne<DetailedAccount>()
                .WithMany()
                .HasForeignKey(x => x.DetailedAccountId);

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_Banks_Code");

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_Banks_Title");
        }
    }
}
