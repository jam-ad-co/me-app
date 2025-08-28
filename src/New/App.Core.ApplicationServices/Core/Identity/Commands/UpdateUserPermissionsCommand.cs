using App.Core.Domain.Core.Identity;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace App.Core.ApplicationServices.Core.Identity.Commands
{
    public class UpdateUserPermissionsCommand : ICommand 
    {
        public UpdateUserPermissionsCommand(int id, List<string> permissions)
        {
            Id = id;
            Permissions = permissions;
        }

        public int Id { get; set; }
        public List<string> Permissions { get; set; }
    }

    public class UpdateUserPermissionsCommandHandler : ApplicationCommandHandler<UpdateUserPermissionsCommand>
    {
        private readonly UserManager<User> userManager;

        public UpdateUserPermissionsCommandHandler(UserManager<User> userManager)
        {
            this.userManager = userManager;
        }

        public override async Task HandleAsync(UpdateUserPermissionsCommand command, CancellationToken cancellationToken = default)
        {
            var user = await userManager.FindByIdAsync(command.Id.ToString());

            user.IfNull().Throw<NotFoundException>();

            var cliams = await userManager.GetClaimsAsync(user);

            await userManager.RemoveClaimsAsync(user, cliams.Where(x => x.Type == CustomClaimTypes.Permission));

            var permissions = command.Permissions.Select(x => new Claim(CustomClaimTypes.Permission, x));
            await userManager.AddClaimsAsync(user, permissions);
        }
    }
}
