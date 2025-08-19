using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.SaleTypes;
using App.Core.Domain.Common.Units;
using App.Core.Domain.Trade.SalesPrices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Trade.SalesPrices
{
    public class SalesPriceTypeConfiguration : IEntityTypeConfiguration<SalesPrice>
    {
        public void Configure(EntityTypeBuilder<SalesPrice> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.SalesPrices), Schemas.Trade);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.ItemId)
                .IsRequired();

            builder.Property(x => x.SaleTypeId)
                .IsRequired();

            builder.Property(x => x.UnitId)
                .IsRequired();

            builder.Property(x => x.Price)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.Discount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.HasOne<Item>()
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesPrices_Items_ItemId");

            builder.HasOne<SaleType>()
                .WithMany()
                .HasForeignKey(x => x.SaleTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesPrices_SaleTypes_SaleTypeId");

            builder.HasOne<Unit>()
                .WithMany()
                .HasForeignKey(x => x.UnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesPrices_Units_UnitId");

            builder.HasIndex(x => new { x.ItemId, x.SaleTypeId, x.UnitId })
                .IsUnique()
                .HasDatabaseName("UIX_SalesPrices_ItemId_SaleTypeId_UnitId");

            builder.HasIndex(x => x.SaleTypeId)
                .HasDatabaseName("IX_SalesPrices_SaleTypeId");

            builder.HasIndex(x => x.UnitId)
                .HasDatabaseName("IX_SalesPrices_UnitId");
        }
    }
}
