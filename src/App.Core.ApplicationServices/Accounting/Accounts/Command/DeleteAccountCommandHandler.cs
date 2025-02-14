using App.Core.Domain.Accounting.Accounts.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class DeleteAccountCommandHandler : CommandHandler<DeleteAccountCommand>
    {
        private readonly IAccountsRepository accountsRepository;

        public DeleteAccountCommandHandler(IAccountsRepository accountsRepository)
        {
            this.accountsRepository = accountsRepository;
        }

        public override async Task HandleAsync(DeleteAccountCommand command, CancellationToken cancellationToken = default)
        {
            var account = await accountsRepository.GetAsync(command.Id, cancellationToken);

            account.IfNull().Throw<NotFoundException>();

            account.Delete();

            await accountsRepository.RemoveAsync(account, cancellationToken);
        }
    }

}