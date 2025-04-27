using App.Core.Domain.Common.BankTransactionHistories;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankTransactionHistories.Command
{
    public class DeleteBankTransactionHistoryCommand : ICommand
    {
        public DeleteBankTransactionHistoryCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class DeleteBankTransactionHistoryCommandHandler : CommandHandler<DeleteBankTransactionHistoryCommand>
    {
        private readonly IBankTransactionHistoriesRepository historiesRepository;

        public DeleteBankTransactionHistoryCommandHandler(IBankTransactionHistoriesRepository historiesRepository)
        {
            this.historiesRepository = historiesRepository;
        }

        public override async Task HandleAsync(DeleteBankTransactionHistoryCommand command, CancellationToken cancellationToken = default)
        {
            var history = await historiesRepository.GetAsync(command.Id, cancellationToken);
            history.IfNull().Throw<NotFoundException>();

            history.Delete();

            await historiesRepository.RemoveAsync(history);
        }
    }
}
