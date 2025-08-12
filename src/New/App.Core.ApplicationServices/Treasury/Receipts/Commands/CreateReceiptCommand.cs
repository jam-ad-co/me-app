using App.Core.Domain.Treasury.Receipts;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
{
    public class CreateReceiptCommand : ICommand<long>
    {
        public CreateReceiptCommand(long number, string secondaryNumber, int partyId, DateOnly issueDate, string description, 
            List<CashLine> cashLines = null, List<PosLine> posLines = null, List<BankTransferLine> bankTransferLines = null, 
            List<DiscountLine> discountLines = null )
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;
            CashLines = cashLines ?? [];
            PosLines = posLines ?? [];
            BankTransferLines = bankTransferLines ?? [];
            DiscountLines = discountLines ?? [];
        }

        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }

        public List<CashLine> CashLines { get; set; } = [];
        public List<PosLine> PosLines { get; set; } = [];
        public List<BankTransferLine> BankTransferLines { get; set; } = [];
        public List<DiscountLine> DiscountLines { get; set; } = [];

        public record CashLine(int CashDeskId, decimal Amount, string Description);
        public record PosLine(int PosId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description);
        public record BankTransferLine(int BankAccountId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description);
        public record DiscountLine(decimal Amount, string Description);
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

            AddCashLines(command, receipt);

            AddPosLines(command, receipt);

            AddBankTransferLines(command, receipt);

            AddDiscountLines(command, receipt);

            receipt.FinalizeCreation();

            await receiptsRepository.AddAsync(receipt, cancellationToken);

            return id;
        }

        private static void AddCashLines(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var line in command.CashLines)
                receipt.AddCashLine(line.CashDeskId, line.Amount, line.Description);
        }

        private static void AddPosLines(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var line in command.PosLines)
                receipt.AddPosLine(line.PosId, line.IssueDate, line.ReferenceNumber, line.Amount, line.Description);
        }

        private static void AddBankTransferLines(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var line in command.BankTransferLines)
                receipt.AddBankTransferLine(line.BankAccountId, line.IssueDate, line.ReferenceNumber, line.Amount, line.Description);
        }

        private static void AddDiscountLines(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var line in command.DiscountLines)
                receipt.AddDiscountLine(line.Amount, line.Description);
        }
    }
}
