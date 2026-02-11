using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Units;
using App.Core.Domain.Common.Warehouses;
using App.Core.Domain.Inventory.WarehouseTransfers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Inventory.WarehouseTransfers
{
    internal class WarehouseTransferTypeConfiguration : IEntityTypeConfiguration<WarehouseTransfer>
    {
        public void Configure(EntityTypeBuilder<WarehouseTransfer> builder)
        {
            builder.ToTable(nameof(WriteDbContext.WarehouseTransfers), Schemas.Inventory);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.FromWarehouseId)
                .IsRequired();

            builder.Property(x => x.ToWarehouseId)
                .IsRequired();

            builder.Property(x => x.IssueDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.Description)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(WarehouseTransfer.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.HasOne<Warehouse>()
                .WithMany()
                .HasForeignKey(x => x.FromWarehouseId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WarehouseTransfers_Warehouses_FromWarehouseId");

            builder.HasOne<Warehouse>()
                .WithMany()
                .HasForeignKey(x => x.ToWarehouseId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WarehouseTransfers_Warehouses_ToWarehouseId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WarehouseTransfers_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.FromWarehouseId })
                .HasDatabaseName("IX_WarehouseTransfers_FromWarehouseId");

            builder.HasIndex(x => new { x.ToWarehouseId })
                .HasDatabaseName("IX_WarehouseTransfers_ToWarehouseId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_WarehouseTransfers_FiscalPeriodId");

            builder.OwnsMany(x => x.Lines, itemBuilder =>
            {
                itemBuilder.ToTable(nameof(WriteDbContext.WarehouseTransferLines), Schemas.Inventory);

                itemBuilder.WithOwner()
                    .HasForeignKey(x => x.WarehouseTransferId)
                    .HasConstraintName("FK_WarehouseTransferLines_WarehouseTransfers_WarehouseTransferId");

                itemBuilder.HasKey(x => x.Id);

                itemBuilder.Property(x => x.Id)
                    .IsRequired();

                itemBuilder.Property(x => x.WarehouseTransferId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemCode)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseTransferLine.ItemCodeMaxLength);

                itemBuilder.Property(x => x.UnitId)
                    .IsRequired();

                itemBuilder.Property(x => x.Quantity)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Inventory);

                itemBuilder.Property(x => x.BaseUnitQuantity)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Inventory);

                itemBuilder.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseTransferLine.DescriptionMaxLength);

                itemBuilder.HasOne<Item>()
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_WarehouseTransferLines_Items_ItemId");

                itemBuilder.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_WarehouseTransferItems_Units_UnitId");

                itemBuilder.HasIndex(i => new { i.WarehouseTransferId })
                    .IsUnique()
                    .HasDatabaseName("IX_WarehouseTransferItems_WarehouseTransferId");

                itemBuilder.HasIndex(i => new { i.ItemId })
                    .HasDatabaseName("IX_WarehouseTransferItems_ItemId");

                itemBuilder.HasIndex(i => new { i.UnitId })
                    .HasDatabaseName("IX_WarehouseTransferItems_UnitId");
            });

            builder.OwnsMany(x => x.Claims, claim =>
            {
                claim.ToTable(nameof(WriteDbContext.WarehouseTransferClaims), Schemas.Inventory);

                claim.WithOwner()
                    .HasForeignKey(x => x.WarehouseTransferId)
                    .HasConstraintName("FK_WarehouseTransferClaims_WarehouseTransfers_WarehouseTransferId");

                claim.HasKey(x => x.Id);

                claim.Property(x => x.Id)
                    .IsRequired();

                claim.Property(x => x.WarehouseTransferId)
                    .IsRequired();

                claim.Property(x => x.Key)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseTransferClaim.KeyMaxLength);

                claim.Property(x => x.Value)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseTransferClaim.ValueMaxLenght);

                claim.HasIndex(x => new { x.WarehouseTransferId, x.Key })
                    .HasDatabaseName("IX_WarehouseTransferClaims_WarehouseTransferId_Key");
            });
        }
    }
}
