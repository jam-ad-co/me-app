using App.Shared.Domain.Entites;
using App.Framework.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace App.Core.Domain.Core.Identity
{
    public class User : IdentityUser<int>, IHaveVersion, IAuditableEntity
    {
        public string DisplayName { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int Version { get; set; }
        public short CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public short ModifiedBy { get; set; }
        public DateTime ModifiedAt { get; set; }

        public void IncrementVersion()
        {
            Version++;
        }

        public bool IsCurrentVersion(int version)
        {
            return Version == version;
        }
    }

    public class UserClaim : IdentityUserClaim<int> 
    {
    }

    public class Role : IdentityRole<int>, IHaveVersion, IAuditableEntity 
    {
        public bool IsActive { get; set; }
        public int Version { get; set; }
        public short CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public short ModifiedBy { get; set; }
        public DateTime ModifiedAt { get; set; }

        public void IncrementVersion()
        {
            Version++;
        }

        public bool IsCurrentVersion(int version)
        {
            return Version == version;
        }
    }

    public class RoleClaim : IdentityRoleClaim<int> 
    {
    }

    public class UserRole : IdentityUserRole<int> 
    {
    }

    public class UserLogin : IdentityUserLogin<int> 
    {
    }

    public class UserToken : IdentityUserToken<int> 
    {
    }

    public class UserRefreshToken : Entity<int>
    {
        public int UserId { get; set; }
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
