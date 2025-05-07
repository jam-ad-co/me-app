using App.Core.Domain.Core.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructures.Persistence.Entities.Core.Identity
{
    public class UserRefreshTokenTypeConfiguration : IEntityTypeConfiguration<UserRefreshToken>
    {
        public void Configure(EntityTypeBuilder<UserRefreshToken> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.UserRefreshTokens), Schemas.Core);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId)
                .IsRequired();

            builder.Property(x => x.Token)
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(64);

            builder.Property(x => x.ExpiresAt)
                .IsRequired()
                .HasColumnType(ColumnTypes.DateTime);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnType(ColumnTypes.DateTime);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_UserRefreshTokens_UserId");

            builder.HasIndex(x => x.Token)
                .IsUnique()
                .HasDatabaseName("UIX_UserRefreshTokens_Token");
        }
    }
}
