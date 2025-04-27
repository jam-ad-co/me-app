using App.Core.Domain.Common.BankTransactionHistories;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankTransactionHistories.Command
{
    public class CreateBankTransactionHistoryCommand : ICommand<long>
    {
        public CreateBankTransactionHistoryCommand(
            short bankId, DateOnly date, string description, decimal debit, decimal credit,
            BankTransactionType type, long referenceId, short financialPeriodId)
        {
            BankId = bankId;
            Date = date;
            Description = description;
            Debit = debit;
            Credit = credit;
            Type = type;
            ReferenceId = referenceId;
            FinancialPeriodId = financialPeriodId;
        }

        public short BankId { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public BankTransactionType Type { get; set; }
        public long ReferenceId { get; set; }
        public short FinancialPeriodId { get; set; }
    }

    public class CreateBankTransactionHistoryCommandHandler : CommandHandler<CreateBankTransactionHistoryCommand, long>
    {
        private readonly IBankTransactionHistoriesRepository historiesRepository;

        public CreateBankTransactionHistoryCommandHandler(IBankTransactionHistoriesRepository historiesRepository)
        {
            this.historiesRepository = historiesRepository;
        }

        public override async Task<long> HandleAsync(CreateBankTransactionHistoryCommand command, CancellationToken cancellationToken = default)
        {
            var duplicateExists = await historiesRepository.ReferenceExistsAsync(command.Type, command.ReferenceId, cancellationToken);
            duplicateExists.IfTrue().Throw(BankTransactionHistoryExceptions.DuplicateReferenceException());

            var id = await historiesRepository.GenerateNextIdAsync(cancellationToken);

            var history = new BankTransactionHistory(id, command.BankId, command.Date, command.Description, command.Debit,
                command.Credit, command.Type, command.ReferenceId, command.FinancialPeriodId);

            await historiesRepository.AddAsync(history, cancellationToken);

            return id;
        }
    }
}
