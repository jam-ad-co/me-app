using App.Core.Domain.Treasury.Receipts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;

namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
{
    public class UpdateReceiptCommand : ICommand
    {
        public UpdateReceiptCommand(long id, long number, string secondaryNumber, int partyId, DateOnly issueDate, string description,
            int version, List<CashItem> cashItems = null)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;
            Version = version;
            CashItems = cashItems ?? [];
        }

        public long Id { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public int Version { get; set; }

        public List<CashItem> CashItems { get; set; } = [];

        public record CashItem(long Id, int CashDeskId, decimal Amount, string Description, ChangeType ChangeType);
    }

    public class UpdateReceiptCommandHandler : ApplicationCommandHandler<UpdateReceiptCommand>
    {
        private readonly IReceiptsRepository receiptsRepository;

        public UpdateReceiptCommandHandler(IReceiptsRepository receiptsRepository)
        {
            this.receiptsRepository = receiptsRepository;
        }

        public async override Task HandleAsync(UpdateReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var receipt = await receiptsRepository.GetAsync(command.Id, cancellationToken);
            receipt.IfNull().Throw<NotFoundException>();

            receipt.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (command.Number <= 0)
            {
                command.Number = receipt.Number;
            }
            else if (command.Number != receipt.Number)
            {
                var numberExists = await receiptsRepository.NumberExistsAsync(FiscalPeriodId, command.Number, cancellationToken);
                numberExists.IfTrue().Throw(ReceiptExceptions.NumberConflictException);
            }

            receipt.Update(command.Number, command.SecondaryNumber, command.PartyId, command.IssueDate, command.Description);

            UpdateCashItems(command, receipt);

            receipt.FinalizeUpdate();

            await receiptsRepository.UpdateAsync(receipt, cancellationToken);
        }

        private static void UpdateCashItems(UpdateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.CashItems)
            {
                if (item.ChangeType == ChangeType.Added)
                {
                    receipt.AddCashItem(item.CashDeskId, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Updated)
                {
                    receipt.UpdateCashItem(item.Id, item.CashDeskId, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Deleted)
                {
                    receipt.DeleteCashItem(item.Id);
                }
            }
        }
    }
}
