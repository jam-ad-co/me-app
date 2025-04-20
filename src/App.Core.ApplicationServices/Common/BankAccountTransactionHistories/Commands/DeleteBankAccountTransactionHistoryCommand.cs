using App.Core.Domain.Common.BankAccountTransactionHistories;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankAccountTransactionHistories.Commands
{
    public class DeleteBankAccountTransactionHistoryCommand : ICommand
    {
        public DeleteBankAccountTransactionHistoryCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class DeleteBankAccountTransactionHistoryCommandHandler : CommandHandler<DeleteBankAccountTransactionHistoryCommand>
    {
        private readonly IBankAccountTransactionHistoryRepository transactionRepository;

        public DeleteBankAccountTransactionHistoryCommandHandler(IBankAccountTransactionHistoryRepository transactionRepository)
        {
            this.transactionRepository = transactionRepository;
        }

        public override async Task HandleAsync(DeleteBankAccountTransactionHistoryCommand command, CancellationToken cancellationToken = default)
        {
            var transaction = await transactionRepository.GetAsync(command.Id, cancellationToken);

            transaction.IfNull().Throw<NotFoundException>();

            transaction.Delete();

            await transactionRepository.RemoveAsync(transaction);
        }
    }

}
