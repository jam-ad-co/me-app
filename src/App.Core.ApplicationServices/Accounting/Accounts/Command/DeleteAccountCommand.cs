using App.Core.Domain.Accounting.Accounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class DeleteAccountCommand : ICommand
    {
        public DeleteAccountCommand(short id)
        {
            Id = id;
        }

        public short Id { get; }
    }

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