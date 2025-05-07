using App.Core.Domain.Core.Identity;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography;

namespace App.Infrastructures.Persistence.Entities.Core.Identity
{
    [ServiceRegistration(serviceType: typeof(IUserRefreshTokensRepository), lifetime: ServiceLifetime.Scoped)]
    public class UserRefreshTokensRepository : IUserRefreshTokensRepository
    {
        private readonly ApplicationDbContext applicationDbContext;

        public UserRefreshTokensRepository(ApplicationDbContext applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;
        }

        public string GenerateToken()
        {
            var randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            return Convert.ToBase64String(randomBytes);
        }

        public async Task<UserRefreshToken> GetRefreshTokenByTokenAsync(string refreshToken, CancellationToken cancellationToken)
        {
            return await applicationDbContext.UserRefreshTokens
                .FirstOrDefaultAsync(x => x.Token == refreshToken);
        }

        public async Task AddAsync(UserRefreshToken entity, CancellationToken cancellationToken = default) 
        {
            await applicationDbContext.UserRefreshTokens
                .AddAsync(entity);
        }
    }
}
