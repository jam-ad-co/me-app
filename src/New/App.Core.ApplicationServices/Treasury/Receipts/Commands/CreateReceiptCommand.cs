using App.Core.Domain.Treasury.Receipts;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
{
    public class CreateReceiptCommand : ICommand<long>
    {
        public CreateReceiptCommand(long number, string secondaryNumber, int partyId, DateOnly issueDate, string description, 
            List<CashItem> cashItems = null)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;
            CashItems = cashItems ?? [];
        }

        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }

        public List<CashItem> CashItems { get; set; } = [];

        public record CashItem(int CashDeskId, decimal Amount, string Description);
    }

    public class CreateReceiptCommandHandler : ApplicationCommandHandler<CreateReceiptCommand, long>
    {
        private readonly IReceiptsRepository receiptsRepository;

        public CreateReceiptCommandHandler(IReceiptsRepository receiptsRepository)
        {
            this.receiptsRepository = receiptsRepository;
        }

        public async override Task<long> HandleAsync(CreateReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var id = await receiptsRepository.GenerateNextIdAsync(cancellationToken);

            if (command.Number > 0)
            {
                var numberExists = await receiptsRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(ReceiptExceptions.NumberConflictException);
            }
            else
                command.Number = await receiptsRepository.GenerateNextNumberAsync(FiscalPeriodId, cancellationToken);

            var receipt = new Receipt(id, command.Number, command.SecondaryNumber, command.PartyId, command.IssueDate,
                FiscalPeriodId, command.Description);

            AddCashItems(command, receipt);

            receipt.FinalizeCreation();

            await receiptsRepository.AddAsync(receipt, cancellationToken);

            return id;
        }

        private static void AddCashItems(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.CashItems)
                receipt.AddCashItem(item.CashDeskId, item.Amount, item.Description);
        }
    }
}
