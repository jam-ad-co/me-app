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

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Bank.TitleMaxLength);

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_Banks_Title");
        }
    }

}
