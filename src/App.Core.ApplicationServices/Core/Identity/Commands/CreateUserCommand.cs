using App.Core.ApplicationsServices;
using App.Core.Domain.Core.Identity;
using App.Core.Domain.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using Microsoft.AspNetCore.Identity;

namespace App.Core.ApplicationServices.Core.Identity.Commands
{
    public class CreateUserCommand : ICommand<int>
    {
        public CreateUserCommand(string userName, string displayName, string password, string email, bool emailConfirmed, 
            string phoneNumber, bool phoneNumberConfirmed, bool isActive)
        {
            UserName = userName;
            DisplayName = displayName;
            Password = password;
            Email = email;
            EmailConfirmed = emailConfirmed;
            PhoneNumber = phoneNumber;
            PhoneNumberConfirmed = phoneNumberConfirmed;
            IsActive = isActive;
        }

        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateUserCommandHandler : ApplicationCommandHandler<CreateUserCommand, int>
    {
        private readonly UserManager<User> userManager;

        public CreateUserCommandHandler(UserManager<User> userManager)
        {
            this.userManager = userManager;
        }
        public override async Task<int> HandleAsync(CreateUserCommand command, CancellationToken cancellationToken = default)
        {
            var user = new User
            {
                UserName = command.UserName,
                DisplayName = command.DisplayName,
                Email = command.Email,
                EmailConfirmed = command.EmailConfirmed,
                PhoneNumber = command.PhoneNumber,
                PhoneNumberConfirmed = command.PhoneNumberConfirmed,
                IsActive = command.IsActive,
                IsDeleted = false
            };

            var result = await userManager.CreateAsync(user, command.Password);
            result.ThrowIfFailed("ایجاد کاربر با خطا مواجه شد.");

            return user.Id;
        }
    }
}
