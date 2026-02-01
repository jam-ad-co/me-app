using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Trade.SalesReturnInvoices;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.SaleTypes;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Warehouses;
using App.Core.Domain.Common.Units;

namespace App.Infrastructures.Persistence.Entities.Trade.SalesReturnInvoices
{
    internal class SalesReturnInvoicesTypeConfiguration : IEntityTypeConfiguration<SalesReturnInvoice>
    {
        public void Configure(EntityTypeBuilder<SalesReturnInvoice> builder)
        {
            builder.ToTable(nameof(WriteDbContext.SalesReturnInvoices), Schemas.Trade);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.PartyId)
                .IsRequired();

            builder.Property(x => x.SaleTypeId)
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
                .HasMaxLength(SalesReturnInvoice.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesReturnInvoices_Parties_PartyId");

            builder.HasOne<SaleType>()
                .WithMany()
                .HasForeignKey(x => x.SaleTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesReturnInvoices_SaleTypes_SaleTypeId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesReturnInvoices_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.PartyId })
                .HasDatabaseName("IX_SalesReturnInvoices_PartyId");

            builder.HasIndex(x => new { x.SaleTypeId })
                .HasDatabaseName("IX_SalesReturnInvoices_SaleTypeId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_SalesReturnInvoices_FiscalPeriodId");


            builder.OwnsMany(x => x.Items, item =>
            {
                item.ToTable(nameof(WriteDbContext.SalesReturnInvoiceItems), Schemas.Trade);

                item.WithOwner()
                    .HasForeignKey(x => x.SalesReturnInvoiceId)
                    .HasConstraintName("FK_SalesReturnInvoiceItems_SalesReturnInvoices_SalesReturnInvoiceId");

                item.HasKey(x => x.Id);

                item.Property(x => x.Id)
                    .IsRequired();

                item.Property(x => x.SalesReturnInvoiceId)
                    .IsRequired();

                item.Property(x => x.ItemId)
                    .IsRequired();

                item.Property(x => x.ItemCode)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesReturnInvoiceItem.ItemCodeMaxLength);

                item.Property(x => x.ItemTitle)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesReturnInvoiceItem.ItemTitleMaxLength);

                item.Property(x => x.WarehouseId)
                    .IsRequired();

                item.Property(x => x.UnitId)
                    .IsRequired();

                item.Property(x => x.Quantity)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Inventory);

                item.Property(x => x.BaseUnitQuantity)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Inventory);

                item.Property(x => x.UnitPrice)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                item.Property(x => x.GrossAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                item.Property(x => x.DiscountAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                item.Property(x => x.TaxAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                item.Property(x => x.DutyAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                item.Property(x => x.AdditionAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                item.Property(x => x.NetAmount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                item.Property(x => x.Description)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesReturnInvoiceItem.DescriptionMaxLength);

                item.HasOne<Item>()
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SalesReturnInvoiceItems_Items_ItemId");

                item.HasOne<Warehouse>()
                    .WithMany()
                    .HasForeignKey(x => x.WarehouseId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SalesReturnInvoiceItems_Warehouses_WarehouseId");

                item.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SalesReturnInvoiceItems_Units_UnitId");

                item.HasIndex(i => new { i.SalesReturnInvoiceId })
                    .HasDatabaseName("IX_SalesReturnInvoiceItems_SalesReturnInvoiceId");

                item.HasIndex(i => new { i.ItemId })
                    .HasDatabaseName("IX_SalesReturnInvoiceItems_ItemId");

                item.HasIndex(i => new { i.WarehouseId })
                    .HasDatabaseName("IX_SalesReturnInvoiceItems_WarehouseId");

                item.HasIndex(i => new { i.UnitId })
                    .HasDatabaseName("IX_SalesReturnInvoiceItems_UnitId");
            });


            builder.OwnsMany(x => x.Claims, claim =>
            {
                claim.ToTable(nameof(WriteDbContext.SalesReturnInvoiceClaims), Schemas.Trade);

                claim.WithOwner()
                    .HasForeignKey(x => x.SalesReturnInvoiceId)
                    .HasConstraintName("FK_SalesReturnInvoiceClaims_SalesReturnInvoices_SalesReturnInvoiceId");

                claim.HasKey(x => x.Id);

                claim.Property(x => x.Id)
                    .IsRequired();

                claim.Property(x => x.SalesReturnInvoiceId)
                    .IsRequired();

                claim.Property(x => x.Key)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesReturnInvoiceCliam.KeyMaxLength);

                claim.Property(x => x.Value)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesReturnInvoiceCliam.ValueMaxLenght);

                claim.HasIndex(x => new { x.SalesReturnInvoiceId, x.Key })
                    .HasDatabaseName("IX_SalesReturnInvoiceClaims_SalesReturnInvoiceId_Key");
            });
        }
    }
}
