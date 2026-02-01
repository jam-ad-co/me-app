using App.Core.Domain.Common.FiscalPeriods;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Warehouses;
using App.Core.Domain.Common.Units;
using App.Core.Domain.Trade.PurchaseInvoices;
using App.Core.Domain.Trade.PurchaseInvoices;

namespace App.Infrastructures.Persistence.Entities.Trade.PurchaseInvoices
{
    internal class PurchaseInvoicesTypeConfiguration : IEntityTypeConfiguration<PurchaseInvoice>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoice> builder)
        {
            builder.ToTable(nameof(WriteDbContext.PurchaseInvoices), Schemas.Trade);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.SecondaryNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(PurchaseInvoice.SecondaryNumberMaxLength);

            builder.Property(x => x.PartyId)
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
                .HasMaxLength(PurchaseInvoice.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PurchaseInvoices_Parties_PartyId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PurchaseInvoices_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.PartyId })
                .HasDatabaseName("IX_PurchaseInvoices_PartyId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_PurchaseInvoices_FiscalPeriodId");


            builder.OwnsMany(x => x.Items, itemBuilder =>
            {
                itemBuilder.ToTable(nameof(WriteDbContext.PurchaseInvoiceItems), Schemas.Trade);

                itemBuilder.WithOwner()
                    .HasForeignKey(x => x.PurchaseInvoiceId)
                    .HasConstraintName("FK_PurchaseInvoiceItems_Invoices_InvoiceId");

                itemBuilder.HasKey(x => x.Id);

                itemBuilder.Property(x => x.Id)
                    .IsRequired();

                itemBuilder.Property(x => x.PurchaseInvoiceId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemCode)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(PurchaseInvoiceItem.ItemCodeMaxLength);

                itemBuilder.Property(x => x.ItemTitle)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(PurchaseInvoiceItem.ItemTitleMaxLength);

                itemBuilder.Property(x => x.WarehouseId)
                    .IsRequired();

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
                    .HasMaxLength(PurchaseInvoiceItem.DescriptionMaxLength);

                itemBuilder.HasOne<Item>()
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PurchaseInvoiceItems_Items_ItemId");

                itemBuilder.HasOne<Warehouse>()
                    .WithMany()
                    .HasForeignKey(x => x.WarehouseId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PurchaseInvoiceItems_Warehouses_WarehouseId");

                itemBuilder.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PurchaseInvoiceItems_Units_UnitId");

                itemBuilder.HasIndex(i => new { i.PurchaseInvoiceId })
                    .IsUnique()
                    .HasDatabaseName("IX_PurchaseInvoiceItems_InvoiceId");

                itemBuilder.HasIndex(i => new { i.ItemId })
                    .HasDatabaseName("IX_PurchaseInvoiceItems_ItemId");

                itemBuilder.HasIndex(i => new { i.WarehouseId })
                    .HasDatabaseName("IX_PurchaseInvoiceItems_WarehouseId");

                itemBuilder.HasIndex(i => new { i.UnitId })
                    .HasDatabaseName("IX_PurchaseInvoiceItems_UnitId");
            });

            builder.OwnsMany(x => x.Claims, claim =>
            {
                claim.ToTable(nameof(WriteDbContext.PurchaseInvoiceClaims), Schemas.Trade);

                claim.WithOwner()
                    .HasForeignKey(x => x.PurchaseInvoiceId)
                    .HasConstraintName("FK_PurchaseInvoiceClaims_PurchaseInvoices_PurchaseInvoiceId");

                claim.HasKey(x => x.Id);

                claim.Property(x => x.Id)
                    .IsRequired();

                claim.Property(x => x.PurchaseInvoiceId)
                    .IsRequired();

                claim.Property(x => x.Key)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(PurchaseInvoiceCliam.KeyMaxLength);

                claim.Property(x => x.Value)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(PurchaseInvoiceCliam.ValueMaxLenght);

                claim.HasIndex(x => new { x.PurchaseInvoiceId, x.Key })
                    .HasDatabaseName("IX_PurchaseInvoiceClaims_PurchaseInvoiceId_Key");
            });
        }
    }
}
