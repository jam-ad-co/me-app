using App.Core.Domain.Core.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Core.Identity
{
    public class RoleTypeConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Roles), Schemas.Core);

            builder.Property(x => x.IsActive)
                .IsRequired();
        }
    }

}
