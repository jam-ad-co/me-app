using App.Core.Domain.Core.Identity;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using Microsoft.AspNetCore.Identity;

namespace App.Core.ApplicationServices.Core.Identity.Commands
{
    public class UpdateUserPasswordCommand : ICommand 
    {
        public UpdateUserPasswordCommand(int id, string newPassword, int? version)
        {
            Id = id;
            NewPassword = newPassword;
            Version = version;
        }

        public int Id { get; set; }
        public string NewPassword { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateUserPasswordCommandHandler : ApplicationCommandHandler<UpdateUserPasswordCommand>
    {
        private readonly UserManager<User> userManager;

        public UpdateUserPasswordCommandHandler(UserManager<User> userManager)
        {
            this.userManager = userManager;
        }
        public override async Task HandleAsync(UpdateUserPasswordCommand command, CancellationToken cancellationToken = default)
        {
            var user = await userManager.FindByIdAsync(command.Id.ToString());

            user.IfNull().Throw<NotFoundException>();

            user.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var result = await userManager.ResetPasswordAsync(user, token, command.NewPassword);

            result.ThrowIfFailed();
        }
    }
}
