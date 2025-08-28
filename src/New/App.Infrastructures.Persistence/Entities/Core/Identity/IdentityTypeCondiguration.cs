using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Core.Identity;

namespace App.Infrastructures.Persistence.Entities.Core.Identity
{
    public class UserTypeConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.Users), Schemas.Core);

            builder.Property(x => x.DisplayName)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.IsDeleted)
                .IsRequired();
        }
    }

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

    public class UserClaimTypeConfiguration : IEntityTypeConfiguration<UserClaim>
    {
        public void Configure(EntityTypeBuilder<UserClaim> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.UserClaims), Schemas.Core);
        }
    }

    public class UserLoginTypeConfiguration : IEntityTypeConfiguration<UserLogin>
    {
        public void Configure(EntityTypeBuilder<UserLogin> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.UserLogins), Schemas.Core);
        }
    }

    public class UserRoleTypeConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.UserRoles), Schemas.Core);
        }
    }

    public class UserTokenTypeConfiguration : IEntityTypeConfiguration<UserToken>
    {
        public void Configure(EntityTypeBuilder<UserToken> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.UserTokens), Schemas.Core);
        }
    }

    public class RoleClaimTypeConfiguration : IEntityTypeConfiguration<RoleClaim>
    {
        public void Configure(EntityTypeBuilder<RoleClaim> builder)
        {
            builder.ToTable(nameof(ApplicationDbContext.RoleClaims), Schemas.Core);
        }
    }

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
