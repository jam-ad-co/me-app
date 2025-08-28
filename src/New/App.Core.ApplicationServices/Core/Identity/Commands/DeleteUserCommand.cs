using App.Core.Domain.Core.Identity;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using Microsoft.AspNetCore.Identity;

namespace App.Core.ApplicationServices.Core.Identity.Commands
{
    public class DeleteUserCommand : ICommand 
    {
        public DeleteUserCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteUserCommandHandler : ApplicationCommandHandler<DeleteUserCommand>
    {
        private readonly UserManager<User> userManager;

        public DeleteUserCommandHandler(UserManager<User> userManager)
        {
            this.userManager = userManager;
        }
        public override async Task HandleAsync(DeleteUserCommand command, CancellationToken cancellationToken = default)
        {
            var user = await userManager.FindByIdAsync(command.Id.ToString());

            user.IfNull().Throw<NotFoundException>();

            user.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var result = await userManager.DeleteAsync(user);

            result.ThrowIfFailed();
        }
    }
}
