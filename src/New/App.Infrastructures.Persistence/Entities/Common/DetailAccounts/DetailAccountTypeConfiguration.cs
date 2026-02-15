using App.Core.Domain.Common.DetailAccounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.DetailAccounts
{
    internal class DetailAccountTypeConfiguration : IEntityTypeConfiguration<DetailAccount>
    {
        public void Configure(EntityTypeBuilder<DetailAccount> builder)
        {
            builder.ToTable(nameof(WriteDbContext.DetailAccounts), Schemas.Common);

            builder.HasKey(a => a.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(a => a.Code)
                .IsRequired()
                .HasMaxLength(DetailAccount.CodeMaxLength);

            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(DetailAccount.TitleMaxLength);

            builder.Property(a => a.Type)
                .IsRequired()
                .HasConversion<short>();

            builder.Property(a => a.IsActive)
                .IsRequired();

            builder.HasIndex(x => new { x.Type, x.Code })
                .IsUnique()
                .HasDatabaseName("UIX_DetailAccounts_Type_Code");
        }
    }
}
