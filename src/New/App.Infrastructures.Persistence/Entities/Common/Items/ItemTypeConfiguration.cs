using App.Core.Domain.Common.Items;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Warehouses;
using App.Core.Domain.Common.Units;
using App.Core.Domain.Common.Groups;

namespace App.Infrastructures.Persistence.Entities.Common.Items
{
    internal class ItemTypeConfiguration : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Items), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Item.CodeMaxLength);

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Item.TitleMaxLength);

            builder.Property(x => x.Type)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(x => x.GroupId)
                .IsRequired(false);

            builder.Property(x => x.PrimaryUnitId)
                .IsRequired();

            builder.Property(x => x.DefaultWarehouseId)
                .IsRequired(false);

            builder.Property(x => x.DefaultTaxPercent)
                .IsRequired()
                .HasColumnType(ColumnTypes.Percent);

            builder.Property(x => x.DefaultDutyPercent)
                .IsRequired()
                .HasColumnType(ColumnTypes.Percent);

            builder.Property(x => x.IsExemptFromPurchaseTaxesAndDuties)
                .IsRequired();

            builder.Property(x => x.IsExemptFromSalesTaxesAndDuties)
                .IsRequired();

            builder.Property(x => x.MinimumStockLevel)
                .IsRequired(false)
                .HasColumnType(ColumnTypes.Inventory);

            builder.Property(x => x.MaximumStockLevel)
                .IsRequired(false)
                .HasColumnType(ColumnTypes.Inventory);

            builder.Property(x => x.Description)
                .IsRequired(false)
                .IsUnicode()
                .HasMaxLength(Item.DescriptionMaxLength);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasOne<Warehouse>()
                .WithMany()
                .HasForeignKey(x => x.DefaultWarehouseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Items_Warehouses_DefaultWarehouseId");

            builder.HasOne<Unit>()
                .WithMany()
                .HasForeignKey(x => x.PrimaryUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Items_Units_PrimaryUnitId");

            builder.HasOne<Group>()
                .WithMany()
                .HasForeignKey(x => x.GroupId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Items_Groups_GroupId");

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_Items_Code");

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_Items_Title");

            builder.HasIndex(x => x.DefaultWarehouseId)
                .HasDatabaseName("IX_Items_DefaultWarehouseId");

            builder.HasIndex(x => x.PrimaryUnitId)
                .HasDatabaseName("IX_Items_PrimaryUnitId");

            builder.HasIndex(x => x.GroupId)
                .HasDatabaseName("IX_Items_GroupId");


            builder.OwnsMany(x => x.Codes, code =>
            {
                code.ToTable(nameof(ApplicationDbContext.ItemCodes), Schemas.Common);

                code.WithOwner()
                    .HasForeignKey("ItemId")
                    .HasConstraintName("FK_ItemCodes_Items_ItemId");

                code.HasKey(x => x.Id);

                code.Property(x => x.Code)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(Item.CodeMaxLength);

                code.Property(x => x.UnitId)
                    .IsRequired(false);

                code.Property(x => x.IsPrimary)
                    .IsRequired();

                code.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ItemCodes_UnitId");

                code.HasIndex(x => x.Code)
                    .IsUnique()
                    .HasDatabaseName("UIX_ItemCodes_Code");

                code.HasIndex(x => new { x.ItemId, x.IsPrimary } )
                    .IsUnique()
                    .HasDatabaseName("UIX_ItemCodes_ItemId_IsPrimary");

                code.HasIndex(x => x.UnitId)
                    .HasDatabaseName("IX_ItemCodes_UnitId");
            });


            builder.OwnsMany(x => x.Units, unit =>
            {
                unit.ToTable(nameof(ApplicationDbContext.ItemUnits), Schemas.Common);

                unit.WithOwner()
                    .HasForeignKey(x => x.ItemId)
                    .HasConstraintName("FK_ItemUnits_Items_ItemId");

                unit.HasKey(x => x.Id);

                unit.Property(x => x.UnitId)
                    .IsRequired();

                unit.Property(x => x.ConversionRate)
                    .IsRequired()
                    .HasColumnType("decimal(19,4)");

                unit.Property(x => x.IsPrimary)
                    .IsRequired();

                unit.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ItemUnits_UnitId");

                unit.HasIndex(x => new { x.ItemId, x.UnitId })
                    .IsUnique()
                    .HasDatabaseName("UIX_ItemUnits_ItemId_UnitId");

                unit.HasIndex(x => x.ItemId)
                    .IsUnique()
                    .HasFilter("[IsPrimary] = 1")
                    .HasDatabaseName("UIX_ItemUnits_ItemId_Primary");

                unit.HasIndex(x => x.UnitId)
                    .HasDatabaseName("IX_ItemUnits_UnitId");
            });
        }
    }
}
