using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Units;
using App.Core.Domain.Common.Warehouses;
using App.Core.Domain.Inventory.WarehouseIssues;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Inventory.WarehouseIssues
{
    internal class WarehouseIssueTypeConfiguration : IEntityTypeConfiguration<WarehouseIssue>
    {
        public void Configure(EntityTypeBuilder<WarehouseIssue> builder)
        {
            builder.ToTable(nameof(WriteDbContext.WarehouseIssues), Schemas.Inventory);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Type)
                .IsRequired()
                .HasConversion<short>();

            builder.Property(x => x.Number)
                .IsRequired();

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
                .HasMaxLength(WarehouseIssue.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.Property(x => x.IssuerSystem)
                .IsRequired();

            builder.Property(x => x.IssuerReferenceId)
                .IsUnicode(false)
                .IsRequired(false)
                .HasMaxLength(WarehouseIssue.IssuerReferenceIdMaxLength);

            builder.Property(x => x.IssuerReferenceNumber)
                .IsUnicode(false)
                .IsRequired(false)
                .HasMaxLength(WarehouseIssue.IssuerReferenceNumberMaxLength);

            builder.HasOne<Warehouse>()
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WarehouseIssues_Warehouses_WarehouseId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WarehouseIssues_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.WarehouseId })
                .HasDatabaseName("IX_WarehouseIssues_WarehouseId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_WarehouseIssues_FiscalPeriodId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Type })
                .IsUnique()
                .HasDatabaseName("UIX_WarehouseIssues_Type");

            builder.OwnsMany(x => x.Lines, itemBuilder =>
            {
                itemBuilder.ToTable(nameof(WriteDbContext.WarehouseIssueLines), Schemas.Inventory);

                itemBuilder.WithOwner()
                    .HasForeignKey(x => x.WarehouseIssueId)
                    .HasConstraintName("FK_WarehouseIssueLines_WarehouseIssues_WarehouseIssueId");

                itemBuilder.HasKey(x => x.Id);

                itemBuilder.Property(x => x.Id)
                    .IsRequired();

                itemBuilder.Property(x => x.WarehouseIssueId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemId)
                    .IsRequired();

                itemBuilder.Property(x => x.ItemCode)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseIssueLine.ItemCodeMaxLength);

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
                    .HasMaxLength(WarehouseIssueLine.DescriptionMaxLength);

                itemBuilder.HasOne<Item>()
                    .WithMany()
                    .HasForeignKey(x => x.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_WarehouseIssueLines_Items_ItemId");

                itemBuilder.HasOne<Unit>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_WarehouseIssueItems_Units_UnitId");

                itemBuilder.HasIndex(i => new { i.WarehouseIssueId })
                    .IsUnique()
                    .HasDatabaseName("IX_WarehouseIssueItems_WarehouseIssueId");

                itemBuilder.HasIndex(i => new { i.ItemId })
                    .HasDatabaseName("IX_WarehouseIssueItems_ItemId");

                itemBuilder.HasIndex(i => new { i.UnitId })
                    .HasDatabaseName("IX_WarehouseIssueItems_UnitId");
            });

            builder.OwnsMany(x => x.Claims, claim =>
            {
                claim.ToTable(nameof(WriteDbContext.WarehouseIssueClaims), Schemas.Inventory);

                claim.WithOwner()
                    .HasForeignKey(x => x.WarehouseIssueId)
                    .HasConstraintName("FK_WarehouseIssueClaims_WarehouseIssues_WarehouseIssueId");

                claim.HasKey(x => x.Id);

                claim.Property(x => x.Id)
                    .IsRequired();

                claim.Property(x => x.WarehouseIssueId)
                    .IsRequired();

                claim.Property(x => x.Key)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseIssueClaim.KeyMaxLength);

                claim.Property(x => x.Value)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(WarehouseIssueClaim.ValueMaxLenght);

                claim.HasIndex(x => new { x.WarehouseIssueId, x.Key })
                    .HasDatabaseName("IX_WarehouseIssueClaims_WarehouseIssueId_Key");
            });
        }
    }
}
