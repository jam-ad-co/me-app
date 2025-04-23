using App.Core.Domain.Common.CashBoxTransactionHistories;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.CreateCashBoxTransactionHistories.Commands
{
    public class UpdateCashBoxTransactionHistoryCommand : ICommand
    {
        public UpdateCashBoxTransactionHistoryCommand(long id, short cashBoxId, DateOnly date, string description, decimal debit, decimal credit)
        {
            Id = id;
            CashBoxId = cashBoxId;
            Date = date;
            Description = description;
            Debit = debit;
            Credit = credit;
        }

        public long Id { get; set; }
        public short CashBoxId { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }

    public class UpdateCashBoxTransactionHistoryCommandHandler : CommandHandler<UpdateCashBoxTransactionHistoryCommand>
    {
        private readonly ICashBoxTransactionHistoriesRepository cashBoxTransactionHistoriesRepository;

        public UpdateCashBoxTransactionHistoryCommandHandler(ICashBoxTransactionHistoriesRepository cashBoxTransactionHistoriesRepository)
        {
            this.cashBoxTransactionHistoriesRepository = cashBoxTransactionHistoriesRepository;
        }

        public override async Task HandleAsync(UpdateCashBoxTransactionHistoryCommand command, CancellationToken cancellationToken = default)
        {
            var transactionHistory = await cashBoxTransactionHistoriesRepository.GetAsync(command.Id, cancellationToken);
            transactionHistory.IfNull().Throw<NotFoundException>();

            transactionHistory.Update(command.CashBoxId, command.Date, command.Description, command.Debit, command.Credit);

            await cashBoxTransactionHistoriesRepository.UpdateAsync(transactionHistory, cancellationToken);
        }
    }
}
