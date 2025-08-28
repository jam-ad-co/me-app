using App.Core.ApplicationServices.Core.Identity.Responses;
using App.Core.Domain.Core.Identity;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using Microsoft.AspNetCore.Identity;

namespace App.Core.ApplicationServices.Core.Identity.Commands
{
    public class LoginByRefreshTokenCommand : ICommand<LoginResponse>
    {
        public LoginByRefreshTokenCommand(string refreshToken)
        {
            RefreshToken = refreshToken;
        }

        public string RefreshToken { get; set; }
    }

    public class RefreshTokenCommandHandler : ApplicationCommandHandler<LoginByRefreshTokenCommand, LoginResponse>
    {
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly ITokenProvider tokenProvider;
        private readonly IUserRefreshTokensRepository userTokensRepository;

        public RefreshTokenCommandHandler(IUserRefreshTokensRepository userTokensRepository,
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ITokenProvider tokenProvider)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.tokenProvider = tokenProvider;
            this.userTokensRepository = userTokensRepository;
        }

        public override async Task<LoginResponse> HandleAsync(LoginByRefreshTokenCommand command, CancellationToken cancellationToken = default)
        {
            var token = await userTokensRepository.GetRefreshTokenByTokenAsync(command.RefreshToken, cancellationToken);

            var tokenIsNotValid = token == null || token.IsActive == false || token.ExpiresAt <= DateTime.Now;
            tokenIsNotValid.IfTrue().Throw(BadRequestException.Create("توکن معتبر نیست."));

            var user = await userManager.FindByIdAsync(token.UserId.ToString());

            var userIsNotValid = user == null || !user.IsActive || user.IsDeleted;
            userIsNotValid.IfTrue().Throw(BadRequestException.Create("کاربر معتبر نیست."));

            await userTokensRepository.RemoveAsync(token, cancellationToken);

            var claims = await userManager.GetClaimsAsync(user);

            var permissions = claims.Where(x => x.Type == CustomClaimTypes.Permission)
                .Select(x => x.Value);

            var jwt = tokenProvider.GenerateJwtToken(user);
            var refreshToken = await tokenProvider.GenerateRefreshTokenAsync(user, cancellationToken);

            return new LoginResponse
            {
                AccessToken = jwt.Token,
                AccessTokenExpiresAt = jwt.ExpiresAt,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiresAt = refreshToken.ExpiresAt,
                Permissions = permissions,
                Profile = new(user.UserName, user.DisplayName)
            };
        }
    }
}
