using App.Shared.Domain;

namespace App.Core.Domain.Core.Identity
{
    public interface IUserRefreshTokensRepository : IRepository<UserRefreshToken, int>
    {
        Task<string> GenerateTokenAsync();
        Task<UserRefreshToken> GetRefreshTokenByTokenAsync(string refreshToken, CancellationToken cancellationToken);
    }
}
