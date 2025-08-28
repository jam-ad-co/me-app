using App.Core.Domain.Core.Identity;
using App.Framework.DI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace App.Infrastructures.Persistence.Entities.Core.Identity
{
    [ServiceRegistration(serviceType: typeof(ITokenProvider), lifetime: ServiceLifetime.Scoped)]
    public class TokenProvider : ITokenProvider
    {
        private readonly IConfiguration configuration;
        private readonly IUserRefreshTokensRepository userRefreshTokensRepository;
        private readonly SigningCredentials signingCredentials;
        private readonly string issuer;
        private readonly string audience;
        private readonly int expiryDurationInMinutes;

        public TokenProvider(IConfiguration configuration, 
            IUserRefreshTokensRepository userRefreshTokensRepository)
        {
            this.configuration = configuration;
            this.userRefreshTokensRepository = userRefreshTokensRepository;
            issuer = configuration["Jwt:Issuer"];
            audience = configuration["Jwt:Audience"];
            expiryDurationInMinutes = Convert.ToInt32(configuration["Jwt:TokenExpiresInMinutes"]);

            var key = Encoding.ASCII.GetBytes(configuration["Jwt:Secret"]);
            signingCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature);
        }

        public (string Token, DateTime ExpiresAt) GenerateJwtToken(User user, List<Claim> claims = null)
        {
            if(claims == null)
                claims = new List<Claim>();

            var expirationTime = DateTime.Now.AddMinutes(expiryDurationInMinutes);

            var newClaims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString(), ClaimValueTypes.DateTime),
            };

            claims.AddRange(newClaims);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = issuer,
                Audience = audience,
                Expires = expirationTime.ToUniversalTime(),
                SigningCredentials = signingCredentials,
                Subject = new ClaimsIdentity(claims)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var token = tokenHandler.WriteToken(securityToken);

            return (token, expirationTime);
        }

        public async Task<UserRefreshToken> GenerateRefreshTokenAsync(User user, CancellationToken cancellationToken)
        {
            var refreshToken = await userRefreshTokensRepository.GenerateTokenAsync();
            var expiresAt = DateTime.Now.AddDays(int.Parse(configuration["Jwt:RefreshTokenExpiresInDays"]));

            var refreshTokenEntity = new UserRefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                ExpiresAt = expiresAt,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            await userRefreshTokensRepository.AddAsync(refreshTokenEntity, cancellationToken);

            return refreshTokenEntity;
        }
    }
}
