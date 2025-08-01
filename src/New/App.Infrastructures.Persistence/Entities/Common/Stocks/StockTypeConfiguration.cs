using App.Core.Domain.Common.Stocks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.Stocks
{
    internal class StockTypeConfiguration : IEntityTypeConfiguration<Stock>
    {
        public void Configure(EntityTypeBuilder<Stock> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Stocks), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(Stock.CodeMaxLength);

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Stock.TitleNameMaxLength);

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_Stocks_Code");

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_Stocks_Title");
        }
    }
}
