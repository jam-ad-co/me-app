using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Banks;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.BankAccounts
{
    [ServiceRegistration(serviceType: typeof(IBankAccountsRepository), lifetime: ServiceLifetime.Scoped)]
    public class BankAccountsRepository : Repository<BankAccount, int>, IBankAccountsRepository
    {
        public BankAccountsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return ApplicationDbContext.BankAccounts
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return ApplicationDbContext.BankAccounts
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }

    public class BankAccountTypeConfiguration : IEntityTypeConfiguration<BankAccount>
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

            builder.Property(x => x.BankId)
                .IsRequired();

            builder.Property(x => x.BranchName)
                .IsRequired()
                .HasMaxLength(BankAccount.BranchNameMaxLength);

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

            builder.HasOne<Bank>()
                .WithMany()
                .HasForeignKey(x => x.BankId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BankAccouonts_Banks_BankId");

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_BankAccounts_Code");

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_BankAccounts_Title");

            builder.HasIndex(x => x.BankId)
                .IsUnique()
                .HasDatabaseName("UIX_BankAccounts_BankId");
        }
    }
}
