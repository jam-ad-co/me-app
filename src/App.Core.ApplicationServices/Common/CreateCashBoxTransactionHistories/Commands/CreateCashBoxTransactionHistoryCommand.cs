using App.Core.Domain.Common.CashBoxTransactionHistories;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.CreateCashBoxTransactionHistories.Commands
{
    public class CreateCashBoxTransactionHistoryCommand : ICommand<long>
    {
        public CreateCashBoxTransactionHistoryCommand(short cashBoxId, DateOnly date, string description, decimal debit, decimal credit,
            CashBoxTransactionHistoryType type, long referenceId, short financialPeriodId)
        {
            CashBoxId = cashBoxId;
            Date = date;
            Description = description;
            Debit = debit;
            Credit = credit;
            Type = type;
            ReferenceId = referenceId;
            FinancialPeriodId = financialPeriodId;
        }

        public short CashBoxId { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public CashBoxTransactionHistoryType Type { get; set; }
        public long ReferenceId { get; set; }
        public short FinancialPeriodId { get; set; }
    }

    public class CreateCashBoxTransactionHistoryCommandHandler : CommandHandler<CreateCashBoxTransactionHistoryCommand, long>
    {
        private readonly ICashBoxTransactionHistoriesRepository cashBoxTransactionHistoriesRepository;

        public CreateCashBoxTransactionHistoryCommandHandler(ICashBoxTransactionHistoriesRepository cashBoxTransactionHistoriesRepository)
        {
            this.cashBoxTransactionHistoriesRepository = cashBoxTransactionHistoriesRepository;
        }

        public override async Task<long> HandleAsync(CreateCashBoxTransactionHistoryCommand command, CancellationToken cancellationToken = default)
        {
            var typeAndReferenceIdExists = await cashBoxTransactionHistoriesRepository.ReferenceExistsAsync(
                command.Type, command.ReferenceId, cancellationToken);
            typeAndReferenceIdExists.IfTrue().Throw(CashBoxTransactionHistoriesExceptions.TypeAndReferenceIdConflictException);

            var id = await cashBoxTransactionHistoriesRepository.GenerateNextIdAsync(cancellationToken);
            var transactionHistory = new CashBoxTransactionHistory(id, command.CashBoxId, command.Date, command.Description,
                command.Debit, command.Credit, command.Type, command.ReferenceId, command.FinancialPeriodId);

            await cashBoxTransactionHistoriesRepository.AddAsync(transactionHistory, cancellationToken);

            return id;
        }
    }
}
