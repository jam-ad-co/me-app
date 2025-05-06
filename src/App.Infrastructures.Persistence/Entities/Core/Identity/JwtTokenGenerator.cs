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
    [ServiceRegistration(serviceType: typeof(IJwtTokenGenerator), lifetime: ServiceLifetime.Singleton)]
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly IConfiguration configuration;
        private readonly SigningCredentials signingCredentials;
        private readonly string issuer;
        private readonly string audience;
        private readonly int expiryDurationInMinutes;

        public JwtTokenGenerator(IConfiguration configuration)
        {
            this.configuration = configuration;
            issuer = configuration["Jwt:Issuer"];
            audience = configuration["Jwt:Audience"];
            expiryDurationInMinutes = Convert.ToInt32(configuration["Jwt:TokenExpiresInMinutes"]);

            var key = Encoding.ASCII.GetBytes(configuration["Jwt:Secret"]);
            signingCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature);
        }

        public (string Token, DateTime ExpiresAt) GenerateJwtToken(User user, IList<string> permissions)
        {
            var expirationTime = DateTime.UtcNow.AddMinutes(expiryDurationInMinutes);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString(), ClaimValueTypes.DateTime),
                new Claim("userId", user.Id.ToString())
            };

            claims.AddRange(permissions.Select(x => new Claim("permission", x)));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = issuer,
                Audience = audience,
                Expires = expirationTime,
                SigningCredentials = signingCredentials,
                Subject = new ClaimsIdentity(claims)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var token = tokenHandler.WriteToken(securityToken);

            return (token, expirationTime);
        }
    }
}
