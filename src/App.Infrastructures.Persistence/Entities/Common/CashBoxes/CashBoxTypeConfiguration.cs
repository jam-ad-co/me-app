using App.Core.Domain.Common.CashBoxes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.CashBoxes
{
    internal class CashBoxTypeConfiguration : IEntityTypeConfiguration<CashBox>
    {
        public void Configure(EntityTypeBuilder<CashBox> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.CashBoxes), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(CashBox.CodeMaxLength);

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(CashBox.DisplayNameMaxLength);

            builder.Property(x => x.OpeningDate)
                .IsRequired()
                .HasColumnType("date")
                .HasConversion(
                    date => date.ToDateTime(TimeOnly.MinValue),
                    dateTime => DateOnly.FromDateTime(dateTime));

            builder.HasMany(x => x.OpeningBalances)
                .WithOne()
                .HasForeignKey(x => x.CashBoxId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.BalanceSnaptshots)
                .WithOne()
                .HasForeignKey(x => x.CashBoxId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_CashBoxes_Code");

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_CashBoxes_Title");
        }
    }
}
