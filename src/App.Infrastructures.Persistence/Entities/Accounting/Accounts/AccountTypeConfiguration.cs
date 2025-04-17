using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Accounting.Accounts;

namespace App.Infrastructures.Persistence.Entities.Accounting.Accounts
{
    public class AccountTypeConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Accounts), Schemas.Accounting);

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Id)
                .ValueGeneratedNever();

            builder.Property(a => a.Code)
                .IsRequired()
                .HasMaxLength(Account.CodeMaxLength);

            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(Account.TitleMaxLength);

            builder.Property(a => a.Type)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(a => a.Level)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(a => a.NormalBalance)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(a => a.CheckNormalBalance)
                .IsRequired();

            builder.Property(a => a.ParentId)
                .IsRequired(false);

            builder.HasMany(a => a.Children)
                .WithOne(a => a.Parent)
                .HasForeignKey(a => a.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_Accounts_Title");

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_Accounts_Code");

        }
    }

}
