using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Groups;

namespace App.Infrastructures.Persistence.Entities.Common.Groups
{
    internal class GroupTypeConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Groups), Schemas.Common);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(Group.TitleMaxLength);

            builder.Property(x => x.Type)
                .IsRequired()
                .HasConversion<int>();

            builder.HasIndex(x => new { x.Type, x.Title })
                .IsUnique()
                .HasDatabaseName("UIX_Groups_Tyme_Title");
        }
    }
}
