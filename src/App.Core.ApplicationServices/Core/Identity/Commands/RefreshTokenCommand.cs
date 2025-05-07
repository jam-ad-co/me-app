using App.Core.ApplicationsServices;
using App.Core.Domain.Core.Identity;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using Microsoft.AspNetCore.Identity;

namespace App.Core.ApplicationServices.Core.Identity.Commands
{
    public class RefreshTokenCommand : ICommand<LoginUserResultDto> 
    {
        public RefreshTokenCommand(string refreshToken)
        {
            RefreshToken = refreshToken;
        }

        public string RefreshToken { get; set; }
    }

    public class RefreshTokenCommandHandler : ApplicationCommandHandler<RefreshTokenCommand, LoginUserResultDto>
    {
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly ITokenProvider tokenProvider;
        private readonly IUserRefreshTokensRepository userTokensRepository;
        private readonly IUsersRepository usersRepository;

        public RefreshTokenCommandHandler(IUserRefreshTokensRepository userTokensRepository,
            IUsersRepository usersRepository,
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ITokenProvider tokenProvider)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.tokenProvider = tokenProvider;
            this.userTokensRepository = userTokensRepository;
            this.usersRepository = usersRepository;
        }

        public override async Task<LoginUserResultDto> HandleAsync(RefreshTokenCommand command, CancellationToken cancellationToken = default)
        {
            var token = await userTokensRepository.GetRefreshTokenByTokenAsync(command.RefreshToken, cancellationToken);
            
            var tokenIsNotValid = token == null || token.IsActive == false || token.ExpiresAt <= DateTime.Now;
            tokenIsNotValid.IfTrue().Throw(BadRequestException.Create("توکن معتبر نیست."));

            var user = await usersRepository.GetAsync(token.UserId);

            var userIsNotValid = user == null || !user.IsActive || user.IsDeleted;
            userIsNotValid.IfTrue().Throw(BadRequestException.Create("کاربر معتبر نیست."));

            token.IsActive = false;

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
                RefreshTokenExpiresAt = token.ExpiresAt
            };
        }
    }
}
