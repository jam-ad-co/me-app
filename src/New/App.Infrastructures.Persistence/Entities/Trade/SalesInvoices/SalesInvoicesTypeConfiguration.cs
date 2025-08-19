using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.SaleTypes;
using App.Core.Domain.Common.Warehouses;
using App.Core.Domain.Common.Units;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using App.Core.Domain.Trade.SalesInvoices;

namespace App.Infrastructures.Persistence.Entities.Trade.SalesInvoices
{
    internal class SalesInvoicesTypeConfiguration : IEntityTypeConfiguration<SalesInvoice>
    {
        public void Configure(EntityTypeBuilder<SalesInvoice> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.SalesInvoices), Schemas.Trade);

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

            builder.Property(x => x.TotalItemDiscountAmount)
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

            builder.Property(x => x.TotalItemNetAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.ExtraDiscountAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.PayableAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.Description)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(SalesInvoice.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesInvoices_Parties_PartyId");

            builder.HasOne<SaleType>()
                .WithMany()
                .HasForeignKey(x => x.SaleTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesInvoices_SaleTypes_SaleTypeId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesInvoices_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.PartyId })
                .HasDatabaseName("IX_SalesInvoices_PartyId");

            builder.HasIndex(x => new { x.SaleTypeId })
                .HasDatabaseName("IX_SalesInvoices_SaleTypeId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_SalesInvoices_FiscalPeriodId");


            builder.OwnsMany(x => x.Items, item =>
            {
                item.ToTable(nameof(ApplicationDbContext.SalesInvoiceItems), Schemas.Trade);

                item.WithOwner()
                    .HasForeignKey(x => x.SalesInvoiceId)
                    .HasConstraintName("FK_SalesInvoiceItems_SalesInvoices_SalesInvoiceId");

                item.HasKey(x => x.Id);

                item.Property(x => x.Id)
                    .IsRequired();

                item.Property(x => x.SalesInvoiceId)
                    .IsRequired();

                item.Property(x => x.ItemId)
                    .IsRequired();

                item.Property(x => x.ItemCode)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesInvoiceItem.ItemCodeMaxLength);

                item.Property(x => x.ItemTitle)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesInvoiceItem.ItemTitleMaxLength);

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
                    .HasMaxLength(SalesInvoiceItem.DescriptionMaxLength);

                item.HasOne<Item>()
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SalesInvoiceItems_Items_ItemId");

                item.HasOne<Warehouse>()
                    .WithMany()
                    .HasForeignKey(x => x.WarehouseId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SalesInvoiceItems_Warehouses_WarehouseId");

                item.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SalesInvoiceItems_Units_UnitId");

                item.HasIndex(i => new { i.SalesInvoiceId })
                    .IsUnique()
                    .HasDatabaseName("IX_SalesInvoiceItems_SalesInvoiceId");

                item.HasIndex(i => new { i.ItemId })
                    .HasDatabaseName("IX_SalesInvoiceItems_ItemId");

                item.HasIndex(i => new { i.WarehouseId })
                    .HasDatabaseName("IX_SalesInvoiceItems_WarehouseId");

                item.HasIndex(i => new { i.UnitId })
                    .HasDatabaseName("IX_SalesInvoiceItems_UnitId");
            });


            builder.OwnsMany(x => x.Claims, claim =>
            {
                claim.ToTable(nameof(ApplicationDbContext.SalesInvoiceClaims), Schemas.Trade);

                claim.WithOwner()
                    .HasForeignKey(x => x.SalesInvoiceId)
                    .HasConstraintName("FK_SalesInvoiceClaims_SalesInvoices_SalesInvoiceId");

                claim.HasKey(x => x.Id);

                claim.Property(x => x.Id)
                    .IsRequired();

                claim.Property(x => x.SalesInvoiceId)
                    .IsRequired();

                claim.Property(x => x.Key)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesInvoiceCliam.KeyMaxLength);

                claim.Property(x => x.Value)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesInvoiceCliam.ValueMaxLenght);

                claim.HasIndex(x => new { x.SalesInvoiceId, x.Key })
                    .HasDatabaseName("IX_SalesInvoiceClaims_SalesInvoiceId_Key");
            });
        }
    }
}
