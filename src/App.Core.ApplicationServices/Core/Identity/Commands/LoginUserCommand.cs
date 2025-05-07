using App.Core.ApplicationsServices;
using App.Core.Domain.Core.Identity;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace App.Core.ApplicationServices.Core.Identity.Commands
{
    public class LoginUserCommand : ICommand<LoginUserResultDto>
    {
        public LoginUserCommand(string userName, string password)
        {
            UserName = userName;
            Password = password;
        }

        public string UserName { get; set; }
        public string Password { get; set; }
    }
    public class LoginUserResultDto
    {
        public string AccessToken { get; set; }
        public DateTime AccessTokenExpiresAt { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiresAt { get; set; }
    }

    public class LoginUserCommandHandler : ApplicationCommandHandler<LoginUserCommand, LoginUserResultDto>
    {
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly ITokenProvider tokenProvider;

        public LoginUserCommandHandler(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ITokenProvider tokenProvider)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.tokenProvider = tokenProvider;
        }

        public override async Task<LoginUserResultDto> HandleAsync(LoginUserCommand command, CancellationToken cancellationToken = default)
        {
            var user = await userManager.FindByNameAsync(command.UserName);

            if (user == null || !user.IsActive || user.IsDeleted)
                throw new BadRequestException("نام کاربری یا رمز عبور اشتباه است.");

            var result = await signInManager.CheckPasswordSignInAsync(user, command.Password, false);
            if (!result.Succeeded)
                throw new BadRequestException("نام کاربری یا رمز عبور اشتباه است.");

            // TODO: get permissions from db
            var permissions = new List<string>()
            {
                "users.create",
                "users.delete"
            };
            var jwt = tokenProvider.GenerateJwtToken(user, permissions);
            var refreshToken = await tokenProvider.GenerateRefreshTokenAsync(user, cancellationToken);

            return new LoginUserResultDto
            {
                AccessToken = jwt.Token,
                AccessTokenExpiresAt = jwt.ExpiresAt,

                RefreshToken = refreshToken.Token,
                RefreshTokenExpiresAt = refreshToken.ExpiresAt
            };
        }
    }
}
