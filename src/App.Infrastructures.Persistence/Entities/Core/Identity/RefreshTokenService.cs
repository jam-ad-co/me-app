using App.Core.Domain.Core.Identity;
using App.Framework.DI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Core.Identity
{
    [ServiceRegistration(serviceType: typeof(IRefreshTokenService), lifetime: ServiceLifetime.Scoped)]
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly ApplicationDbContext context;
        private readonly IConfiguration configuration;
        private readonly IUserRefreshTokensRepository userRefreshTokensRepository;

        public RefreshTokenService(ApplicationDbContext context, 
            IConfiguration configuration, 
            IUserRefreshTokensRepository userRefreshTokensRepository)
        {
            this.context = context;
            this.configuration = configuration;
            this.userRefreshTokensRepository = userRefreshTokensRepository;
        }

        public async Task<(string Token, DateTime ExpiresAt)> GenerateAndStoreAsync(User user)
        {
            var refreshToken = userRefreshTokensRepository.GenerateToken();
            var expiresAt = DateTime.UtcNow.AddDays(int.Parse(configuration["Jwt:RefreshTokenExpiresInDays"]));

            var refreshTokenEntity = new UserRefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                ExpiresAt = expiresAt,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await context.UserRefreshTokens.AddAsync(refreshTokenEntity);
            await context.SaveChangesAsync();

            return (refreshToken, expiresAt);
        }
    }

}
