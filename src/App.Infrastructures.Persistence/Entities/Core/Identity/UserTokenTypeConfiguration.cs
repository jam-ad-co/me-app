using App.Core.Domain.Core.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Core.Identity
{
    public class UserTokenTypeConfiguration : IEntityTypeConfiguration<UserToken>
    {
        public void Configure(EntityTypeBuilder<UserToken> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.UserTokens), Schemas.Core);

            builder.Property(x => x.ExpiresAt)
                .IsRequired()
                .HasColumnType(ColumnTypes.DateTime);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnType(ColumnTypes.DateTime);
        }
    }
}
