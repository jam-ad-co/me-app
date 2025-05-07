namespace App.Core.Domain.Core.Identity
{
    public interface IUserRefreshTokensRepository
    {
        string GenerateToken();
        Task<UserRefreshToken> GetRefreshTokenByTokenAsync(string refreshToken, CancellationToken cancellationToken);
        Task AddAsync(UserRefreshToken entity, CancellationToken cancellationToken = default);
    }
}
