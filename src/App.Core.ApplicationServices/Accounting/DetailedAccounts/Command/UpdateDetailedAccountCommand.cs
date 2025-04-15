using App.Core.Domain.Accounting.DetailedAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class UpdateDetailedAccountCommand : ICommand
    {
        public UpdateDetailedAccountCommand(int id, string code, string title, bool isActive)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateDetailedAccountCommandHandler : CommandHandler<UpdateDetailedAccountCommand>
    {
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public UpdateDetailedAccountCommandHandler(IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public override async Task HandleAsync(UpdateDetailedAccountCommand command, CancellationToken cancellationToken = default)
        {
            var detailedAccount = await detailedAccountsRepository.GetAsync(command.Id, cancellationToken);
            detailedAccount.IfNull().Throw<NotFoundException>();

            if (command.Code != detailedAccount.Code)
            {
                var codeExists = await detailedAccountsRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeExists.IfTrue().Throw(DetailedAccountExceptions.DetailedAccountCodeConflictException);
            }

            detailedAccount.Update(command.Code, command.Title, command.IsActive);

            await detailedAccountsRepository.UpdateAsync(detailedAccount, cancellationToken);
        }
    }
}
