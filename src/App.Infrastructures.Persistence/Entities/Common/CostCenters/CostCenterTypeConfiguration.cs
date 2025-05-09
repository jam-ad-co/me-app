using App.Core.Domain.Common.CostCenters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.CostCenters
{
    internal class CostCenterTypeConfiguration : IEntityTypeConfiguration<CostCenter>
    {
        public void Configure(EntityTypeBuilder<CostCenter> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.CostCenters), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(CostCenter.CodeMaxLength);

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(CostCenter.TitleMaxLength);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.DetailedAccountId)
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_CostCenters_Code");

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_CostCenters_Title");
        }
    }
}
