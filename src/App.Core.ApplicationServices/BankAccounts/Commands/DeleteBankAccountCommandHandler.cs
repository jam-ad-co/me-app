using App.Core.Domain.BankAccounts.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.BankAccounts.Commands
{
    public class DeleteBankAccountCommandHandler : CommandHandler<DeleteBankAccountCommand>
    {
        private readonly IBankAccountsRespository bankAccountsRespository;

        public DeleteBankAccountCommandHandler(IBankAccountsRespository bankAccountsRespository)
        {
            this.bankAccountsRespository = bankAccountsRespository;
        }

        public async override Task HandleAsync(DeleteBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            var bankAccount = await bankAccountsRespository.GetAsync(command.Id, cancellationToken);

            bankAccount.IfNull().Throw<NotFoundException>();

            bankAccount.Delete();

            await bankAccountsRespository.RemoveAsync(bankAccount, cancellationToken);
        }
    }
}
