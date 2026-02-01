using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Trade.SalesProformaInvoices;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.SaleTypes;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Units;

namespace App.Infrastructures.Persistence.Entities.Trade.SalesProformaInvoices
{
    internal class SalesProformaInvoicesTypeConfiguration : IEntityTypeConfiguration<SalesProformaInvoice>
    {
        public void Configure(EntityTypeBuilder<SalesProformaInvoice> builder)
        {
            builder.ToTable(nameof(WriteDbContext.SalesProformaInvoices), Schemas.Trade);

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

            builder.Property(x => x.ExpireDate)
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
                .HasMaxLength(SalesProformaInvoice.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesProformaInvoices_Parties_PartyId");

            builder.HasOne<SaleType>()
                .WithMany()
                .HasForeignKey(x => x.SaleTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesProformaInvoices_SaleTypes_SaleTypeId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SalesProformaInvoices_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.PartyId })
                .HasDatabaseName("IX_SalesProformaInvoices_PartyId");

            builder.HasIndex(x => new { x.SaleTypeId })
                .HasDatabaseName("IX_SalesProformaInvoices_SaleTypeId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_SalesProformaInvoices_FiscalPeriodId");


            builder.OwnsMany(x => x.Items, item =>
            {
                item.ToTable(nameof(WriteDbContext.SalesProformaInvoiceItems), Schemas.Trade);

                item.WithOwner()
                    .HasForeignKey(x => x.SalesProformaInvoiceId)
                    .HasConstraintName("FK_SalesProformaInvoiceItems_SalesProformaInvoices_SalesProformaInvoiceId");

                item.HasKey(x => x.Id);

                item.Property(x => x.Id)
                    .IsRequired();

                item.Property(x => x.SalesProformaInvoiceId)
                    .IsRequired();

                item.Property(x => x.ItemId)
                    .IsRequired();

                item.Property(x => x.ItemCode)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesProformaInvoiceItem.ItemCodeMaxLength);

                item.Property(x => x.ItemTitle)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesProformaInvoiceItem.ItemTitleMaxLength);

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
                    .HasMaxLength(SalesProformaInvoiceItem.DescriptionMaxLength);

                item.HasOne<Item>()
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SalesProformaInvoiceItems_Items_ItemId");

                item.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SalesProformaInvoiceItems_Units_UnitId");

                item.HasIndex(i => new { i.SalesProformaInvoiceId })
                    .HasDatabaseName("IX_SalesProformaInvoiceItems_SalesProformaInvoiceId");

                item.HasIndex(i => new { i.ItemId })
                    .HasDatabaseName("IX_SalesProformaInvoiceItems_ItemId");

                item.HasIndex(i => new { i.UnitId })
                    .HasDatabaseName("IX_SalesProformaInvoiceItems_UnitId");
            });


            builder.OwnsMany(x => x.Claims, claim =>
            {
                claim.ToTable(nameof(WriteDbContext.SalesProformaInvoiceClaims), Schemas.Trade);

                claim.WithOwner()
                    .HasForeignKey(x => x.SalesProformaInvoiceId)
                    .HasConstraintName("FK_SalesProformaInvoiceClaims_SalesProformaInvoices_SalesProformaInvoiceId");

                claim.HasKey(x => x.Id);

                claim.Property(x => x.Id)
                    .IsRequired();

                claim.Property(x => x.SalesProformaInvoiceId)
                    .IsRequired();

                claim.Property(x => x.Key)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesProformaInvoiceCliam.KeyMaxLength);

                claim.Property(x => x.Value)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(SalesProformaInvoiceCliam.ValueMaxLenght);

                claim.HasIndex(x => new { x.SalesProformaInvoiceId, x.Key })
                    .HasDatabaseName("IX_SalesProformaInvoiceClaims_SalesProformaInvoiceId_Key");
            });
        }
    }
}
