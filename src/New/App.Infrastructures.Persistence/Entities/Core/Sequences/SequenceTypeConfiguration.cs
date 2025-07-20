using App.Core.Domain.Core.Sequences;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Core.Sequences
{
    public class SequenceTypeConfiguration : IEntityTypeConfiguration<Sequence>
    {
        public void Configure(EntityTypeBuilder<Sequence> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Sequences), Schemas.Core);

            builder.HasKey(x => x.Name);

            builder.Property(x => x.Name)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(256);

            builder.Property(x => x.CurrentValue)
                .IsRequired();
        }
    }
}
