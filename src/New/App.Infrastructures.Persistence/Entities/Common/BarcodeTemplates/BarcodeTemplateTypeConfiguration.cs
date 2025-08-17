using App.Core.Domain.Common.BarcodeTemplates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Common.BarcodeTemplates
{
    public class BarcodeTemplateTypeConfiguration : IEntityTypeConfiguration<BarcodeTemplate>
    {
        public void Configure(EntityTypeBuilder<BarcodeTemplate> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.BarcodeTemplates), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(BarcodeTemplate.TitleMaxLength);

            builder.Property(x => x.Mask)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(BarcodeTemplate.MaskMaxLength);

            builder.Property(x => x.SqlLikeMask)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(BarcodeTemplate.SqlLikeMaskMaxLength);

            builder.Property(x => x.Type)
                .IsRequired()
                .HasConversion<short>();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.Description)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(BarcodeTemplate.DescriptionMaxLength);

            builder.HasIndex(x => x.Mask)
                .IsUnique()
                .HasDatabaseName("UIX_BarcodeTemplates_Mask");
        }
    }
}
