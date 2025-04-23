using App.Core.Domain.Common.CashBoxTransactionHistories;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.CreateCashBoxTransactionHistories.Commands
{
    public class DeleteCashBoxTransactionHistoryCommand : ICommand
    {
        public DeleteCashBoxTransactionHistoryCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class DeleteCashBoxTransactionHistoryCommandHandler : CommandHandler<DeleteCashBoxTransactionHistoryCommand>
    {
        private readonly ICashBoxTransactionHistoriesRepository cashBoxTransactionHistoriesRepository;

        public DeleteCashBoxTransactionHistoryCommandHandler(ICashBoxTransactionHistoriesRepository cashBoxTransactionHistoriesRepository)
        {
            this.cashBoxTransactionHistoriesRepository = cashBoxTransactionHistoriesRepository;
        }

        public override async Task HandleAsync(DeleteCashBoxTransactionHistoryCommand command, CancellationToken cancellationToken = default)
        {
            var transactionHistory = await cashBoxTransactionHistoriesRepository.GetAsync(command.Id, cancellationToken);
            transactionHistory.IfNull().Throw<NotFoundException>();

            transactionHistory.Delete();

            await cashBoxTransactionHistoriesRepository.RemoveAsync(transactionHistory, cancellationToken);
        }
    }
}
