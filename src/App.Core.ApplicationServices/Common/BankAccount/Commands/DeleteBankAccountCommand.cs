using App.Core.Domain.Common.BankAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankAccounts.Commands
{
    public class DeleteBankAccountCommand : ICommand
    {
        public DeleteBankAccountCommand(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
    }

    public class DeleteBankAccountCommandHandler : CommandHandler<DeleteBankAccountCommand>
    {
        private readonly IBankAccountsRepository bankAccountsRepository;

        public DeleteBankAccountCommandHandler(IBankAccountsRepository bankAccountsRepository)
        {
            this.bankAccountsRepository = bankAccountsRepository;
        }

        public override async Task HandleAsync(DeleteBankAccountCommand command,
            CancellationToken cancellationToken = default)
        {
            var bankAccount = await bankAccountsRepository.GetAsync(command.Id, cancellationToken);
            bankAccount.IfNull().Throw<NotFoundException>();

            bankAccount.Delete();

            await bankAccountsRepository.RemoveAsync(bankAccount, cancellationToken);
        }
    }
}
