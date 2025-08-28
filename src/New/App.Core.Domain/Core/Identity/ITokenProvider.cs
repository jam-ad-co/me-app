using System.Security.Claims;

namespace App.Core.Domain.Core.Identity
{
    public interface ITokenProvider 
    {
        (string Token, DateTime ExpiresAt) GenerateJwtToken(User user, List<Claim> claims = null);
        Task<UserRefreshToken> GenerateRefreshTokenAsync(User user, CancellationToken cancellationToken = default);
    }
}
