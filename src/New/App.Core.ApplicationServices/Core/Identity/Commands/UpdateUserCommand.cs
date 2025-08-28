using App.Core.Domain.Core.Identity;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using Microsoft.AspNetCore.Identity;

namespace App.Core.ApplicationServices.Core.Identity.Commands
{
    public class UpdateUserCommand : ICommand
    {
        public UpdateUserCommand(int id, string userName, string displayName, string email, bool emailConfirmed,
            string phoneNumber, bool phoneNumberConfirmed, bool isActive, int? version)
        {
            Id = id;
            UserName = userName;
            DisplayName = displayName;
            Email = email;
            EmailConfirmed = emailConfirmed;
            PhoneNumber = phoneNumber;
            PhoneNumberConfirmed = phoneNumberConfirmed;
            IsActive = isActive;
            Version = version;
        }

        public int Id { get; set; }
        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public bool IsActive { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateUserCommandHandler : ApplicationCommandHandler<UpdateUserCommand>
    {
        private readonly UserManager<User> userManager;

        public UpdateUserCommandHandler(UserManager<User> userManager)
        {
            this.userManager = userManager;
        }

        public override async Task HandleAsync(UpdateUserCommand command, CancellationToken cancellationToken = default)
        {
            var user = await userManager.FindByIdAsync(command.Id.ToString());

            user.IfNull().Throw<NotFoundException>();

            user.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            user.UserName = command.UserName;
            user.DisplayName = command.DisplayName;
            user.Email = command.Email;
            user.EmailConfirmed = command.EmailConfirmed;
            user.PhoneNumber = command.PhoneNumber;
            user.PhoneNumberConfirmed = command.PhoneNumberConfirmed;
            user.IsActive = command.IsActive;

            await userManager.UpdateAsync(user);
        }
    }
}
