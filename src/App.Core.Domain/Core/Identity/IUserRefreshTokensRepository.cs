namespace App.Core.Domain.Core.Identity
{
    public interface IUserRefreshTokensRepository
    {
        Task<UserRefreshToken> GetRefreshTokenByTokenAsync(string refreshToken, CancellationToken cancellationToken);
        string GenerateToken();
    }
}
