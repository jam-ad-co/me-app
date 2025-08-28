using App.Core.Domain.Core.Identity;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography;

namespace App.Infrastructures.Persistence.Entities.Core.Identity
{
    [ServiceRegistration(serviceType: typeof(IUserRefreshTokensRepository), lifetime: ServiceLifetime.Scoped)]
    public class UserRefreshTokensRepository : Repository<UserRefreshToken, int>, IUserRefreshTokensRepository
    {
        public UserRefreshTokensRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public Task<string> GenerateTokenAsync()
        {
            var randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            var result = Convert.ToBase64String(randomBytes);
            return Task.FromResult(result);
        }

        public async Task<UserRefreshToken> GetRefreshTokenByTokenAsync(string refreshToken, CancellationToken cancellationToken)
        {
            return await ApplicationDbContext.UserRefreshTokens
                .FirstOrDefaultAsync(x => x.Token == refreshToken);
        }
    }
}
