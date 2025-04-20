using App.Core.Domain.Common.PartyTransactionHistories;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.PartyTransactionHistories.Commands
{
    public class CreatePartyTransactionHistoryCommand : ICommand<long>
    {
        public CreatePartyTransactionHistoryCommand(int partyId, DateOnly date, string description, decimal debit,
            decimal credit, PartyTransactionHistoryType type, long referenceId, short financialPeriodId)
        {
            PartyId = partyId;
            Date = date;
            Description = description;
            Debit = debit;
            Credit = credit;
            Type = type;
            ReferenceId = referenceId;
            FinancialPeriodId = financialPeriodId;
        }

        public int PartyId { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public PartyTransactionHistoryType Type { get; set; }
        public long ReferenceId { get; set; }
        public short FinancialPeriodId { get; set; }
    }

    public class CreatePartyTransactionHistoryCommandHandler : CommandHandler<CreatePartyTransactionHistoryCommand, long>
    {
        private readonly IPartyTransactionHistoryRepository transactionHistoryRepository;

        public CreatePartyTransactionHistoryCommandHandler(IPartyTransactionHistoryRepository transactionHistoryRepository)
        {
            this.transactionHistoryRepository = transactionHistoryRepository;
        }

        public override async Task<long> HandleAsync(CreatePartyTransactionHistoryCommand command, CancellationToken cancellationToken = default)
        {
            var referenceExists = await transactionHistoryRepository.ReferenceExistsAsync(command.Type, command.ReferenceId, cancellationToken);
            referenceExists.IfTrue().Throw(PartyTransactionHistoryExceptions.DuplicateReferenceException);

            var id = await transactionHistoryRepository.GenerateNextIdAsync(cancellationToken);
            var transaction = new PartyTransactionHistory(id, command.PartyId, command.Date, command.Description,
                command.Debit, command.Credit, command.Type, command.ReferenceId, command.FinancialPeriodId);

            await transactionHistoryRepository.AddAsync(transaction, cancellationToken);

            return id;
        }
    }
}
