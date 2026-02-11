using App.Core.Domain.Common.FiscalPeriods;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Expenses.ExpenseInvoices;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.Expenses;

namespace App.Infrastructures.Persistence.Entities.Expenses.ExpenseInvoices
{
    internal class ExpenseInvoicesTypeConfiguration : IEntityTypeConfiguration<ExpenseInvoice>
    {
        public void Configure(EntityTypeBuilder<ExpenseInvoice> builder)
        {
            builder.ToTable(nameof(WriteDbContext.ExpenseInvoices), Schemas.Expenses);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.SecondaryNumber)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(ExpenseInvoice.SecondaryNumberMaxLength);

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
                .HasMaxLength(ExpenseInvoice.DescriptionMaxLength);

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.HasOne<Party>()
                .WithMany()
                .HasForeignKey(x => x.PartyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ExpenseInvoices_Parties_PartyId");

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ExpenseInvoices_FiscalPeriods_FiscalPeriodId");

            builder.HasIndex(x => new { x.PartyId })
                .HasDatabaseName("IX_ExpenseInvoices_PartyId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_ExpenseInvoices_FiscalPeriodId");


            builder.OwnsMany(x => x.Lines, itemBuilder =>
            {
                itemBuilder.ToTable(nameof(WriteDbContext.ExpenseInvoiceLines), Schemas.Expenses);

                itemBuilder.WithOwner()
                    .HasForeignKey(x => x.ExpenseInvoiceId)
                    .HasConstraintName("FK_ExpenseInvoiceLines_ExpenseInvoices_ExpenseInvoiceId");

                itemBuilder.HasKey(x => x.Id);

                itemBuilder.Property(x => x.Id)
                    .IsRequired();

                itemBuilder.Property(x => x.ExpenseInvoiceId)
                    .IsRequired();

                itemBuilder.Property(x => x.ExpenseId)
                    .IsRequired();

                itemBuilder.Property(x => x.Title)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ExpenseInvoiceLine.TitleMaxLength);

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
                    .HasMaxLength(ExpenseInvoiceLine.DescriptionMaxLength);

                itemBuilder.HasOne<Expense>()
                    .WithMany()
                    .HasForeignKey(x => x.ExpenseId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ExpenseInvoiceLines_Expenses_ExpenseId");

                itemBuilder.HasIndex(i => new { i.ExpenseInvoiceId })
                    .IsUnique(false)
                    .HasDatabaseName("IX_ExpenseInvoiceLines_ExpenseInvoiceId");

                itemBuilder.HasIndex(i => new { i.ExpenseId })
                    .HasDatabaseName("IX_ExpenseInvoiceLines_ExpenseId");
            });

            builder.OwnsMany(x => x.Claims, claim =>
            {
                claim.ToTable(nameof(WriteDbContext.ExpenseInvoiceClaims), Schemas.Expenses);

                claim.WithOwner()
                    .HasForeignKey(x => x.ExpenseInvoiceId)
                    .HasConstraintName("FK_ExpenseInvoiceClaims_ExpenseInvoices_ExpenseInvoiceId");

                claim.HasKey(x => x.Id);

                claim.Property(x => x.Id)
                    .IsRequired();

                claim.Property(x => x.ExpenseInvoiceId)
                    .IsRequired();

                claim.Property(x => x.Key)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ExpenseInvoiceClaim.KeyMaxLength);

                claim.Property(x => x.Value)
                    .IsRequired()
                    .IsUnicode()
                    .HasMaxLength(ExpenseInvoiceClaim.ValueMaxLenght);

                claim.HasIndex(x => new { x.ExpenseInvoiceId, x.Key })
                    .HasDatabaseName("IX_ExpenseInvoiceClaims_ExpenseInvoiceId_Key");
            });
        }
    }
}
