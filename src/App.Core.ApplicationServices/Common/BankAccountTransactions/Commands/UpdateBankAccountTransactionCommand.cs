using App.Core.Domain.Common.BankAccountTransactions;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankAccountTransactions.Commands
{
    public class UpdateBankAccountTransactionCommand : ICommand
    {
        public UpdateBankAccountTransactionCommand(long id, short bankAccountId, DateOnly date, string description,
            decimal increaseAmount, decimal decreaseAmount)
        {
            Id = id;
            BankAccountId = bankAccountId;
            Date = date;
            Description = description;
            IncreaseAmount = increaseAmount;
            DecreaseAmount = decreaseAmount;
        }

        public long Id { get; set; }
        public short BankAccountId { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; }
        public decimal IncreaseAmount { get; set; }
        public decimal DecreaseAmount { get; set; }
    }

    public class UpdateBankAccountTransactionCommandHandler : CommandHandler<UpdateBankAccountTransactionCommand>
    {
        private readonly IBankAccountTransactionRepository transactionRepository;

        public UpdateBankAccountTransactionCommandHandler(IBankAccountTransactionRepository transactionRepository)
        {
            this.transactionRepository = transactionRepository;
        }

        public override async Task HandleAsync(UpdateBankAccountTransactionCommand command, CancellationToken cancellationToken = default)
        {
            var transaction = await transactionRepository.GetAsync(command.Id, cancellationToken);

            transaction.IfNull().Throw<NotFoundException>();

            transaction.Update(command.BankAccountId, command.Date, command.Description, command.IncreaseAmount, command.DecreaseAmount);

            await transactionRepository.UpdateAsync(transaction, cancellationToken);
        }
    }
}
