using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.SaleTypes;
using App.Core.Domain.Common.Stocks;
using App.Core.Domain.Common.Units;
using App.Core.Domain.Sales.Invoices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Sales.Invoices
{
    internal class InvoicesTypeConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Invoices), Schemas.Sales);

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
                .HasMaxLength(Invoice.DescriptionMaxLength);

            builder.Property(x => x.FinancialPeriodId)
                .IsRequired();

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Invoices_Parties_PartyId");

            builder.HasOne<SaleType>()
                .WithMany()
                .HasForeignKey(x => x.SaleTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Invoices_SaleTypes_SaleTypeId");

            builder.HasOne<FinancialPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FinancialPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Invoices_FinancialPeriods_FinancialPeriodId");

            builder.HasIndex(x => new { x.PartyId })
                .HasDatabaseName("IX_Invoices_PartyId");

            builder.HasIndex(x => new { x.SaleTypeId })
                .HasDatabaseName("IX_Invoices_SaleTypeId");

            builder.HasIndex(x => new { x.FinancialPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_Invoices_FinancialPeriodId");


            #region InvoiceItem

            builder.OwnsMany(x => x.Items, itemBuilder =>
            {
                itemBuilder.ToTable(nameof(ApplicationDbContext.InvoiceItems), Schemas.Sales);

                itemBuilder.WithOwner()
                    .HasForeignKey(x => x.InvoiceId)
                    .HasConstraintName("FK_InvoiceItems_Invoices_InvoiceId");

                itemBuilder.HasKey(x => x.Id);

                itemBuilder.Property(x => x.Id)
                    .IsRequired();

                itemBuilder.Property(x => x.InvoiceId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemCode)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(InvoiceItem.ItemCodeMaxLength);

                itemBuilder.Property(x => x.ItemTitle)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(InvoiceItem.ItemTitleMaxLength);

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
                    .HasMaxLength(InvoiceItem.DescriptionMaxLength);

                itemBuilder.HasOne<Item>()
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_InvoiceItems_Items_ItemId");

                itemBuilder.HasOne<Stock>()
                    .WithMany()
                    .HasForeignKey(x => x.WarehouseId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_InvoiceItems_Warehouses_WarehouseId");

                itemBuilder.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_InvoiceItems_Units_UnitId");

                itemBuilder.HasIndex(i => new { i.InvoiceId })
                    .IsUnique()
                    .HasDatabaseName("IX_InvoiceItems_InvoiceId");

                itemBuilder.HasIndex(i => new { i.ItemId })
                    .HasDatabaseName("IX_InvoiceItems_ItemId");

                itemBuilder.HasIndex(i => new { i.WarehouseId })
                    .HasDatabaseName("IX_InvoiceItems_WarehouseId");

                itemBuilder.HasIndex(i => new { i.UnitId })
                    .HasDatabaseName("IX_InvoiceItems_UnitId");
            });

            #endregion
        }
    }
}
