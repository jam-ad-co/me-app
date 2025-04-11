using App.Core.Domain.Accounting.DetailedAccounts.Entites;
using App.Framework.EntityFrameworkCore.ValueGenerators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Accounting.DetailedAccounts
{
    public class DetailedAccountTypeConfiguration : IEntityTypeConfiguration<DetailedAccount>
    {
        public void Configure(EntityTypeBuilder<DetailedAccount> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.DetailedAccounts), Schemas.Accounting);

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Id)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(32)
                .ValueGeneratedNever();

            builder.Property(a => a.Code)
                .IsRequired()
                .HasMaxLength(64);

            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(a => a.Type)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(a => a.IsActive)
                .IsRequired();

            builder.Property(x => x.Version)
                .IsRequired()
                .IsConcurrencyToken()
                .HasValueGenerator<NumberVersionValueGenerator>();

            builder.HasIndex(x => new { x.Type, x.Code })
                .IsUnique()
                .HasDatabaseName("UIX_DetailedAccounts_Code");
        }
    }
}
