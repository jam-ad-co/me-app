using App.Core.Domain.Common.BankAccountTransactions;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankAccountTransactions.Commands
{
    public class DeleteBankAccountTransactionCommand : ICommand
    {
        public DeleteBankAccountTransactionCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class DeleteBankAccountTransactionCommandHandler : CommandHandler<DeleteBankAccountTransactionCommand>
    {
        private readonly IBankAccountTransactionRepository transactionRepository;

        public DeleteBankAccountTransactionCommandHandler(IBankAccountTransactionRepository transactionRepository)
        {
            this.transactionRepository = transactionRepository;
        }

        public override async Task HandleAsync(DeleteBankAccountTransactionCommand command, CancellationToken cancellationToken = default)
        {
            var transaction = await transactionRepository.GetAsync(command.Id, cancellationToken);

            transaction.IfNull().Throw<NotFoundException>();

            transaction.Delete();

            await transactionRepository.RemoveAsync(transaction);
        }
    }

}
