using App.Core.Domain.Common.BankTransactionHistories;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankTransactionHistories.Command
{
    public class UpdateBankTransactionHistoryCommand : ICommand
    {
        public UpdateBankTransactionHistoryCommand(
            long id, short bankId, DateOnly date, string description, decimal debit, decimal credit)
        {
            Id = id;
            BankId = bankId;
            Date = date;
            Description = description;
            Debit = debit;
            Credit = credit;
        }

        public long Id { get; set; }
        public short BankId { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }

    public class UpdateBankTransactionHistoryCommandHandler : CommandHandler<UpdateBankTransactionHistoryCommand>
    {
        private readonly IBankTransactionHistoriesRepository historiesRepository;

        public UpdateBankTransactionHistoryCommandHandler(IBankTransactionHistoriesRepository historiesRepository)
        {
            this.historiesRepository = historiesRepository;
        }

        public override async Task HandleAsync(UpdateBankTransactionHistoryCommand command, CancellationToken cancellationToken = default)
        {
            var history = await historiesRepository.GetAsync(command.Id, cancellationToken);
            history.IfNull().Throw<NotFoundException>();

            history.Update(command.BankId, command.Date, command.Description, command.Debit, command.Credit);
        }
    }
}
