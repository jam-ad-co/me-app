using App.Core.ApplicationServices.Common.BankAccountTransactions.Commands;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.BankAccountTransactions;
using App.Core.Domain.Events;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankAccountTransactions.EventHandlers
{
    public class BankAccountUpdatedEventHandler : IEntityUpdatedHandler<BankAccount>
    {
        private readonly CommandPipeline commandPipeline;
        private readonly IBankAccountTransactionRepository bankAccountTransactionRepository;

        public BankAccountUpdatedEventHandler(CommandPipeline commandPipeline,
            IBankAccountTransactionRepository bankAccountTransactionRepository)
        {
            this.commandPipeline = commandPipeline;
            this.bankAccountTransactionRepository = bankAccountTransactionRepository;
        }

        public async Task HandleAsync(EntityUpdated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
        {
            var bankAccount = domainEvent.Entity;

            var bankAccountTransaction = await bankAccountTransactionRepository.GetByReferenceAsync(BankAccountTransactionType.Opening, bankAccount.Id, cancellationToken);
            bankAccountTransaction.IfNull().Throw<NotFoundException>();

            var command = new UpdateBankAccountTransactionCommand(bankAccountTransaction.Id, bankAccount.Id,
                bankAccountTransaction.Date, bankAccountTransaction.Description, bankAccount.OpeningBalance, 0);

            await commandPipeline.SendAsync(command, cancellationToken);
        }
    }
}
