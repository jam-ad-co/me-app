using App.Core.Domain.Stocks.Entites;
using App.Framework.EntityFrameworkCore.ValueGenerators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Stocks
{
    public class StockEntityTypeConfiguration : IEntityTypeConfiguration<Stock>
    {
        public void Configure(EntityTypeBuilder<Stock> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Stocks), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(256);

            builder.Property(x => x.Version)
                .IsRequired()
                .IsConcurrencyToken()
                .HasValueGenerator<NumberVersionValueGenerator>();

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_Stocks_Title");

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_Stocks_Code");
        }
    }
}
