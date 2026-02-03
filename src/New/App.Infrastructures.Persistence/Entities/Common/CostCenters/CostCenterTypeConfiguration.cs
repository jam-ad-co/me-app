using App.Core.Domain.Common.Nodes;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.CostCenters;

namespace App.Infrastructures.Persistence.Entities.Common.CostCenters
{
    internal class CostCenterTypeConfiguration : IEntityTypeConfiguration<CostCenter>
    {
        public void Configure(EntityTypeBuilder<CostCenter> builder)
        {
            builder.ToTable(nameof(WriteDbContext.CostCenters), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(CostCenter.CodeMaxLength);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(CostCenter.TitleMaxLength);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasOne<Node>()
                .WithMany()
                .HasForeignKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CostCenters_Nodes_Id");

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("UIX_CostCenters_Code");

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_CostCenters_Title");
        }
    }
}
