namespace App.Core.Domain.Core.Identity
{
    public interface ITokenProvider 
    {
        (string Token, DateTime ExpiresAt) GenerateJwtToken(User user, IList<string> permissions);
        Task<UserRefreshToken> GenerateRefreshTokenAsync(User user, CancellationToken cancellationToken = default);
    }
}
