namespace App.Core.Domain.Core.Identity
{
    public interface IRefreshTokenService
    {
        Task<(string Token, DateTime ExpiresAt)> GenerateAndStoreAsync(User user);
    }

}
