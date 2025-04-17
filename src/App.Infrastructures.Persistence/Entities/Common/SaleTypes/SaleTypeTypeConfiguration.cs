using App.Core.Domain.Common.SaleTypes.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.SaleTypes
{
    internal class SaleTypeTypeConfiguration : IEntityTypeConfiguration<SaleType>
    {
        public void Configure(EntityTypeBuilder<SaleType> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.SaleTypes), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(SaleType.TitleMaxLength);

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_SaleTypes_Title");
        }
    }

}
