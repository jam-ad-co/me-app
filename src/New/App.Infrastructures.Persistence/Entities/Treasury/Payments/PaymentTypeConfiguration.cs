using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Treasury.PayableChecks;
using App.Core.Domain.Treasury.Payments;
using App.Core.Domain.Treasury.Payments.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Treasury.Payments
{
    internal class PaymentTypeConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable(nameof(WriteDbContext.Payments), Schemas.Treasury);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.SecondaryNumber)
                .IsRequired(false)
                .IsUnicode()
                .HasMaxLength(Payment.SecondaryNumberMaxLength);

            builder.Property(x => x.DetailAccountId)
                .IsRequired();

            builder.Property(x => x.IssueDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.Property(x => x.FiscalPeriodId)
                .IsRequired();

            builder.Property(x => x.TotalAmount)
                .IsRequired()
                .HasColumnType(ColumnTypes.Money);

            builder.Property(x => x.Description)
                .IsRequired(false)
                .IsUnicode()
                .HasMaxLength(Payment.DescriptionMaxLength);

            builder.Property(x => x.IssuerSystem)
                .IsRequired();

            builder.Property(x => x.Type)
                .IsRequired()
                .HasColumnType(ColumnTypes.Enum)
                .HasConversion(type => type.Id, type => PaymentType.FromId(type));

            builder.HasOne<FiscalPeriod>()
                .WithMany()
                .HasForeignKey(x => x.FiscalPeriodId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Payments_FiscalPeriods_FiscalPeriodId");

            builder.HasOne<DetailAccount>()
                .WithMany()
                .HasForeignKey(x => x.DetailAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Payments_DetailAccounts_DetailAccountId");

            builder.HasIndex(x => new { x.FiscalPeriodId, x.Number })
                .IsUnique()
                .HasDatabaseName("UIX_Payments_FiscalPeriodId_Number");

            builder.HasIndex(x => new { x.DetailAccountId })
                .HasDatabaseName("IX_Payments_DetailAccountId");

            builder.OwnsMany(x => x.Checks, check =>
            {
                check.ToTable(nameof(WriteDbContext.PaymentChecks), Schemas.Treasury);

                check.WithOwner()
                    .HasForeignKey(x => x.PaymentId)
                    .HasConstraintName("FK_PaymentChecks_Payments_PaymentId");

                check.HasKey(x => x.Id);

                check.Property(x => x.PayableCheckId)
                    .IsRequired();

                check.Property(x => x.Amount)
                    .IsRequired()
                    .HasColumnType(ColumnTypes.Money);

                check.HasOne<PayableCheck>()
                    .WithMany()
                    .HasForeignKey(x => x.PayableCheckId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PaymentChecks_PayableChecks_PayableCheckId");

                check.HasIndex(x => x.PayableCheckId)
                    .HasDatabaseName($"IX_PaymentChecks_PayableCheckId");
            });
        }
    }
}
