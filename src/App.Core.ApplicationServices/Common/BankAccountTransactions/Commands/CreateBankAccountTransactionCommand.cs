using App.Core.ApplicationsServices;
using App.Core.Domain.Common.BankAccountTransactions;
using App.Core.Domain.Common.FinancialPeriods;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankAccountTransactions.Commands
{
    public class CreateBankAccountTransactionCommand : ICommand<long>
    {
        public CreateBankAccountTransactionCommand(short bankAccountId, DateOnly date, string description,
            decimal increaseAmount, decimal decreaseAmount, BankAccountTransactionType type, long referenceId, short financialPeriodId)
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
        public BankAccountTransactionType Type { get; set; }
        public long ReferenceId { get; set; }
        public short FinancialPeriodId { get; set; }
    }

    public class CreateBankAccountTransactionCommandHandler : ApplicationCommandHandler<CreateBankAccountTransactionCommand, long>
    {
        private readonly IBankAccountTransactionRepository transactionRepository;

        public CreateBankAccountTransactionCommandHandler(IBankAccountTransactionRepository transactionRepository)
        {
            this.transactionRepository = transactionRepository;
        }

        public override async Task<long> HandleAsync(CreateBankAccountTransactionCommand command, CancellationToken cancellationToken = default)
        {
            var duplicate = await transactionRepository.ExistsAsync(command.Type, command.ReferenceId, cancellationToken);
            duplicate.IfTrue().Throw(BankAccountTransactionExceptions.DuplicateReferenceException);

            var id = await transactionRepository.GenerateNextIdAsync(cancellationToken);
            var transaction = new BankAccountTransaction(id, command.BankAccountId, command.Date, command.Description, 
                command.IncreaseAmount, command.DecreaseAmount, command.Type, command.ReferenceId, command.FinancialPeriodId);

            await transactionRepository.AddAsync(transaction, cancellationToken);

            return id;
        }
    }
}
