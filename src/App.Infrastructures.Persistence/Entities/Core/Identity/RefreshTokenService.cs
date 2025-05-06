using App.Core.Domain.Core.Identity;
using App.Framework.DI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography;

namespace App.Infrastructures.Persistence.Entities.Core.Identity
{
    [ServiceRegistration(serviceType: typeof(IRefreshTokenService), lifetime: ServiceLifetime.Scoped)]
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly ApplicationDbContext context;
        private readonly IConfiguration configuration;

        public RefreshTokenService(ApplicationDbContext context, IConfiguration configuration)
        {
            this.context = context;
            this.configuration = configuration;
        }

        public async Task<(string Token, DateTime ExpiresAt)> GenerateAndStoreAsync(User user)
        {
            var refreshToken = GenerateRefreshToken();
            var expiresAt = DateTime.UtcNow.AddDays(int.Parse(configuration["Jwt:RefreshTokenExpiresInDays"])); 

            var refreshTokenEntity = new UserToken
            {
                LoginProvider = "password",
                Name = "refresh_token",
                UserId = user.Id,
                Value = refreshToken,
                ExpiresAt = expiresAt,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            context.UserTokens.Add(refreshTokenEntity);
            await context.SaveChangesAsync();

            return (refreshToken, expiresAt);
        }

        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            return Convert.ToBase64String(randomBytes);
        }
    }

}
