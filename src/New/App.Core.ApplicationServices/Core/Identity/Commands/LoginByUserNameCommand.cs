using App.Core.ApplicationServices.Core.Identity.Responses;
using App.Core.Domain.Core.Identity;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Shared.ApplicationsServices;
using Microsoft.AspNetCore.Identity;

namespace App.Core.ApplicationServices.Core.Identity.Commands
{
    public class LoginByUserNameCommand : ICommand<LoginResponse>
    {
        public LoginByUserNameCommand(string userName, string password)
        {
            UserName = userName;
            Password = password;
        }

        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public partial class LoginCommandHandler : ApplicationCommandHandler<LoginByUserNameCommand, LoginResponse>
    {
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly ITokenProvider tokenProvider;

        public LoginCommandHandler(UserManager<User> userManager,
            SignInManager<User> signInManager,
            ITokenProvider tokenProvider)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.tokenProvider = tokenProvider;
        }

        public override async Task<LoginResponse> HandleAsync(LoginByUserNameCommand command, CancellationToken cancellationToken = default)
        {
            var user = await userManager.FindByNameAsync(command.UserName);

            if (user == null || !user.IsActive || user.IsDeleted)
                throw new BadRequestException("نام کاربری یا رمز عبور اشتباه است.");

            var result = await signInManager.CheckPasswordSignInAsync(user, command.Password, false);
            if (!result.Succeeded)
                throw new BadRequestException("نام کاربری یا رمز عبور اشتباه است.");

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
