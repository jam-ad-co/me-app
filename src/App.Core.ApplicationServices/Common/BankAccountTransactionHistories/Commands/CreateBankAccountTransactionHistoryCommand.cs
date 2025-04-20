using App.Core.ApplicationsServices;
using App.Core.Domain.Common.BankAccountTransactionHistories;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankAccountTransactionHistories.Commands
{
    public class CreateBankAccountTransactionHistoryCommand : ICommand<long>
    {
        public CreateBankAccountTransactionHistoryCommand(short bankAccountId, DateOnly date, string description,
            decimal increaseAmount, decimal decreaseAmount, BankAccountTransactionHistoryType type, long referenceId, short financialPeriodId)
        {
            BankAccountId = bankAccountId;
            Date = date;
            Description = description;
            IncreaseAmount = increaseAmount;
            DecreaseAmount = decreaseAmount;
            Type = type;
            ReferenceId = referenceId;
            FinancialPeriodId = financialPeriodId;
        }

        public short BankAccountId { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; }
        public decimal IncreaseAmount { get; set; }
        public decimal DecreaseAmount { get; set; }
        public BankAccountTransactionHistoryType Type { get; set; }
        public long ReferenceId { get; set; }
        public short FinancialPeriodId { get; set; }
    }

    public class CreateBankAccountTransactionHistoryCommandHandler : ApplicationCommandHandler<CreateBankAccountTransactionHistoryCommand, long>
    {
        private readonly IBankAccountTransactionHistoryRepository transactionRepository;

        public CreateBankAccountTransactionHistoryCommandHandler(IBankAccountTransactionHistoryRepository transactionRepository)
        {
            this.transactionRepository = transactionRepository;
        }

        public override async Task<long> HandleAsync(CreateBankAccountTransactionHistoryCommand command, CancellationToken cancellationToken = default)
        {
            var duplicate = await transactionRepository.ReferenceExistsAsync(command.Type, command.ReferenceId, cancellationToken);
            duplicate.IfTrue().Throw(BankAccountTransactionHistoryExceptions.DuplicateReferenceException);

            var id = await transactionRepository.GenerateNextIdAsync(cancellationToken);
            var transaction = new BankAccountTransactionHistory(id, command.BankAccountId, command.Date, command.Description, 
                command.IncreaseAmount, command.DecreaseAmount, command.Type, command.ReferenceId, command.FinancialPeriodId);

            await transactionRepository.AddAsync(transaction, cancellationToken);

            return id;
        }
    }
}
