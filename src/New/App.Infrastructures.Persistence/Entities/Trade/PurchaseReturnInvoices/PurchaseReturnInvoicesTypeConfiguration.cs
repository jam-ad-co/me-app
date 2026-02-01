using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Trade.PurchaseReturnInvoices;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Warehouses;
using App.Core.Domain.Common.Units;
using App.Core.Domain.Trade.PurchaseReturnInvoices;

namespace App.Infrastructures.Persistence.Entities.Trade.PurchaseReturnInvoices
{
    internal class PurchaseReturnInvoicesTypeConfiguration : IEntityTypeConfiguration<PurchaseReturnInvoice>
    {
        public void Configure(EntityTypeBuilder<PurchaseReturnInvoice> builder)
        {
            builder.ToTable(nameof(WriteDbContext.PurchaseReturnInvoices), Schemas.Trade);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.SecondaryNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(PurchaseReturnInvoice.SecondaryNumberMaxLength);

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

            builder.Property(x => x.PayableAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.Description)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(PurchaseReturnInvoice.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PurchaseReturnInvoices_Parties_PartyId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PurchaseReturnInvoices_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.PartyId })
                .HasDatabaseName("IX_PurchaseReturnInvoices_PartyId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_PurchaseReturnInvoices_FiscalPeriodId");


            builder.OwnsMany(x => x.Items, itemBuilder =>
            {
                itemBuilder.ToTable(nameof(WriteDbContext.PurchaseReturnInvoiceItems), Schemas.Trade);

                itemBuilder.WithOwner()
                    .HasForeignKey(x => x.PurchaseReturnInvoiceId)
                    .HasConstraintName("FK_PurchaseReturnInvoiceItems_Invoices_InvoiceId");

                itemBuilder.HasKey(x => x.Id);

                itemBuilder.Property(x => x.Id)
                    .IsRequired();

                itemBuilder.Property(x => x.PurchaseReturnInvoiceId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemCode)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(PurchaseReturnInvoiceItem.ItemCodeMaxLength);

                itemBuilder.Property(x => x.ItemTitle)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(PurchaseReturnInvoiceItem.ItemTitleMaxLength);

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
                    .HasMaxLength(PurchaseReturnInvoiceItem.DescriptionMaxLength);

                itemBuilder.HasOne<Item>()
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PurchaseReturnInvoiceItems_Items_ItemId");

                itemBuilder.HasOne<Warehouse>()
                    .WithMany()
                    .HasForeignKey(x => x.WarehouseId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PurchaseReturnInvoiceItems_Warehouses_WarehouseId");

                itemBuilder.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PurchaseReturnInvoiceItems_Units_UnitId");

                itemBuilder.HasIndex(i => new { i.PurchaseReturnInvoiceId })
                    .IsUnique()
                    .HasDatabaseName("IX_PurchaseReturnInvoiceItems_InvoiceId");

                itemBuilder.HasIndex(i => new { i.ItemId })
                    .HasDatabaseName("IX_PurchaseReturnInvoiceItems_ItemId");

                itemBuilder.HasIndex(i => new { i.WarehouseId })
                    .HasDatabaseName("IX_PurchaseReturnInvoiceItems_WarehouseId");

                itemBuilder.HasIndex(i => new { i.UnitId })
                    .HasDatabaseName("IX_PurchaseReturnInvoiceItems_UnitId");
            });

            builder.OwnsMany(x => x.Claims, claim =>
            {
                claim.ToTable(nameof(WriteDbContext.PurchaseReturnInvoiceClaims), Schemas.Trade);

                claim.WithOwner()
                    .HasForeignKey(x => x.PurchaseReturnInvoiceId)
                    .HasConstraintName("FK_PurchaseReturnInvoiceClaims_PurchaseReturnInvoices_PurchaseReturnInvoiceId");

                claim.HasKey(x => x.Id);

                claim.Property(x => x.Id)
                    .IsRequired();

                claim.Property(x => x.PurchaseReturnInvoiceId)
                    .IsRequired();

                claim.Property(x => x.Key)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(PurchaseReturnInvoiceCliam.KeyMaxLength);

                claim.Property(x => x.Value)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(PurchaseReturnInvoiceCliam.ValueMaxLenght);

                claim.HasIndex(x => new { x.PurchaseReturnInvoiceId, x.Key })
                    .HasDatabaseName("IX_PurchaseReturnInvoiceClaims_PurchaseReturnInvoiceId_Key");
            });
        }
    }
}
