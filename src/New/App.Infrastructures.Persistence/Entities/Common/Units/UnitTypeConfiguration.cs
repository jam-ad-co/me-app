using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Units;

namespace App.Infrastructures.Persistence.Entities.Common.Units
{
    internal class UnitTypeConfiguration : IEntityTypeConfiguration<Unit>
    {
        public void Configure(EntityTypeBuilder<Unit> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Units), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Unit.TitleMaxLength);

            builder.HasIndex(x => x.Title)
                .IsUnique()
                .HasDatabaseName("UIX_Units_Title");
        }
    }

}
