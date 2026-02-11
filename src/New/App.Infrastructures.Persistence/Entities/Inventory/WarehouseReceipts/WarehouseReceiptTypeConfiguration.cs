using App.Core.Domain.Common.FiscalPeriods;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Inventory.WarehouseReceipts;
using App.Core.Domain.Common.Warehouses;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Units;

namespace App.Infrastructures.Persistence.Entities.Inventory.WarehouseReceipts
{
    internal class WarehouseReceiptTypeConfiguration : IEntityTypeConfiguration<WarehouseReceipt>
    {
        public void Configure(EntityTypeBuilder<WarehouseReceipt> builder)
        {
            builder.ToTable(nameof(WriteDbContext.WarehouseReceipts), Schemas.Inventory);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Type)
                .IsRequired()
                .HasConversion<short>();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.SecondaryNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(WarehouseReceipt.SecondaryNumberMaxLength);

            builder.Property(x => x.WarehouseId)
                .IsRequired();

            builder.Property(x => x.IssueDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.TotalGrossAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.TotalDiscountAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.TotalTaxAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.TotalDutyAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.TotalAdditionAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.TotalNetAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.Description)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(WarehouseReceipt.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.Property(x => x.IssuerSystem)
                .IsRequired();

            builder.Property(x => x.IssuerReferenceId)
                .IsUnicode(false)
                .IsRequired(false)
                .HasMaxLength(WarehouseReceipt.IssuerReferenceIdMaxLength);

            builder.Property(x => x.IssuerReferenceNumber)
                .IsUnicode(false)
                .IsRequired(false)
                .HasMaxLength(WarehouseReceipt.IssuerReferenceNumberMaxLength);

            builder.HasOne<Warehouse>()
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WarehouseReceipts_Warehouses_WarehouseId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WarehouseReceipts_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.WarehouseId })
                .HasDatabaseName("IX_WarehouseReceipts_WarehouseId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_WarehouseReceipts_FiscalPeriodId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Type })
                .IsUnique()
                .HasDatabaseName("UIX_WarehouseReceipts_Type");

            builder.OwnsMany(x => x.Lines, itemBuilder =>
            {
                itemBuilder.ToTable(nameof(WriteDbContext.WarehouseReceiptLines), Schemas.Inventory);

                itemBuilder.WithOwner()
                    .HasForeignKey(x => x.WarehouseReceiptId)
                    .HasConstraintName("FK_WarehouseReceiptLines_WarehouseReceipts_WarehouseReceiptId");

                itemBuilder.HasKey(x => x.Id);

                itemBuilder.Property(x => x.Id)
                    .IsRequired();

                itemBuilder.Property(x => x.WarehouseReceiptId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemCode)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseReceiptLine.ItemCodeMaxLength);

                itemBuilder.Property(x => x.UnitId)
                    .IsRequired();

                itemBuilder.Property(x => x.Quantity)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Inventory);

                itemBuilder.Property(x => x.BaseUnitQuantity)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Inventory);

                itemBuilder.Property(x => x.UnitPrice)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                itemBuilder.Property(x => x.GrossAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                itemBuilder.Property(x => x.DiscountAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                itemBuilder.Property(x => x.TaxAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                itemBuilder.Property(x => x.DutyAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                itemBuilder.Property(x => x.AdditionAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                itemBuilder.Property(x => x.NetAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                itemBuilder.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseReceiptLine.DescriptionMaxLength);

                itemBuilder.HasOne<Item>()
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_WarehouseReceiptLines_Items_ItemId");

                itemBuilder.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_WarehouseReceiptItems_Units_UnitId");

                itemBuilder.HasIndex(i => new { i.WarehouseReceiptId })
                    .IsUnique()
                    .HasDatabaseName("IX_WarehouseReceiptItems_WarehouseReceiptId");

                itemBuilder.HasIndex(i => new { i.ItemId })
                    .HasDatabaseName("IX_WarehouseReceiptItems_ItemId");

                itemBuilder.HasIndex(i => new { i.UnitId })
                    .HasDatabaseName("IX_WarehouseReceiptItems_UnitId");
            });

            builder.OwnsMany(x => x.Claims, claim =>
            {
                claim.ToTable(nameof(WriteDbContext.WarehouseReceiptClaims), Schemas.Inventory);

                claim.WithOwner()
                    .HasForeignKey(x => x.WarehouseReceiptId)
                    .HasConstraintName("FK_WarehouseReceiptClaims_WarehouseReceipts_WarehouseReceiptId");

                claim.HasKey(x => x.Id);

                claim.Property(x => x.Id)
                    .IsRequired();

                claim.Property(x => x.WarehouseReceiptId)
                    .IsRequired();

                claim.Property(x => x.Key)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseReceiptClaim.KeyMaxLength);

                claim.Property(x => x.Value)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseReceiptClaim.ValueMaxLenght);

                claim.HasIndex(x => new { x.WarehouseReceiptId, x.Key })
                    .HasDatabaseName("IX_WarehouseReceiptClaims_WarehouseReceiptId_Key");
            });
        }
    }
}
