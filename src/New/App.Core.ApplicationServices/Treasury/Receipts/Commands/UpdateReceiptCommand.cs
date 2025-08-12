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
            int version, List<CashLine> cashLines = null, List<PosLine> posLines = null, List<BankTransferLine> bankTransferLines = null,
            List<DiscountLine> discountLines = null)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;
            Version = version;
            CashLines = cashLines ?? [];
            PosLines = posLines ?? [];
            BankTransferLines = bankTransferLines ?? [];    
            DiscountLines = discountLines ?? [];
        }

        public long Id { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public int Version { get; set; }

        public List<CashLine> CashLines { get; set; } = [];
        public List<PosLine> PosLines { get; set; } = [];
        public List<BankTransferLine> BankTransferLines { get; set; } = [];
        public List<DiscountLine> DiscountLines { get; set; } = [];

        public record CashLine(long Id, int CashDeskId, decimal Amount, string Description, ChangeType ChangeType);
        public record PosLine(long Id, int PosId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description, ChangeType ChangeType);
        public record BankTransferLine(long Id, int BankAccountId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description, ChangeType ChangeType);
        public record DiscountLine(long Id, decimal Amount, string Description, ChangeType ChangeType);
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

            UpdateCashLines(command, receipt);

            UpdatePosLines(command, receipt);

            UpdateBankTransferLines(command, receipt);

            UpdateDiscountLines(command, receipt);

            receipt.FinalizeUpdate();

            await receiptsRepository.UpdateAsync(receipt, cancellationToken);
        }

        private static void UpdateCashLines(UpdateReceiptCommand command, Receipt receipt)
        {
            foreach (var line in command.CashLines)
            {
                if (line.ChangeType == ChangeType.Added)
                {
                    receipt.AddCashLine(line.CashDeskId, line.Amount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Updated)
                {
                    receipt.UpdateCashLine(line.Id, line.CashDeskId, line.Amount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Deleted)
                {
                    receipt.DeleteCashLine(line.Id);
                }
            }
        }

        private static void UpdatePosLines(UpdateReceiptCommand command, Receipt receipt)
        {
            foreach (var line in command.PosLines)
            {
                if (line.ChangeType == ChangeType.Added)
                {
                    receipt.AddPosLine(line.PosId, line.IssueDate, line.ReferenceNumber, line.Amount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Updated)
                {
                    receipt.UpdatePosLine(line.Id, line.PosId, line.IssueDate, line.ReferenceNumber, line.Amount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Deleted)
                {
                    receipt.DeletePosLine(line.Id);
                }
            }
        }

        private static void UpdateBankTransferLines(UpdateReceiptCommand command, Receipt receipt)
        {
            foreach (var line in command.BankTransferLines)
            {
                if (line.ChangeType == ChangeType.Added)
                {
                    receipt.AddBankTransferLine(line.BankAccountId, line.IssueDate, line.ReferenceNumber, line.Amount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Updated)
                {
                    receipt.UpdateBankTransferLine(line.Id, line.BankAccountId, line.IssueDate, line.ReferenceNumber, line.Amount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Deleted)
                {
                    receipt.DeletePosLine(line.Id);
                }
            }
        }

        private static void UpdateDiscountLines(UpdateReceiptCommand command, Receipt receipt)
        {
            foreach (var line in command.DiscountLines)
            {
                if (line.ChangeType == ChangeType.Added)
                {
                    receipt.AddDiscountLine(line.Amount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Updated)
                {
                    receipt.UpdateDiscountLine(line.Id, line.Amount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Deleted)
                {
                    receipt.DeletePosLine(line.Id);
                }
            }
        }
    }
}
