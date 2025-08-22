using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Treasury.ReceivableChecks;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
{
    public class CreateReceiptCommand : ICommand<long>
    {
        public CreateReceiptCommand(long number, string secondaryNumber, int partyId, DateOnly issueDate, bool isOpening, string description, 
            List<Cash> cashes = null, List<PosTransaction> posTransactions = null, List<BankTransfer> bankTransfers = null, 
            List<Discount> discounts = null, List<Check> Checks = null)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            IsOpening = isOpening;
            Description = description;
            Cashes = cashes ?? [];
            PosTransactions = posTransactions ?? [];
            BankTransfers = bankTransfers ?? [];
            Discounts = discounts ?? [];
            Checks = Checks ?? [];
        }

        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public bool IsOpening { get; set; }
        public string Description { get; set; }

        public List<Cash> Cashes { get; set; } = [];
        public List<PosTransaction> PosTransactions { get; set; } = [];
        public List<BankTransfer> BankTransfers { get; set; } = [];
        public List<Discount> Discounts { get; set; } = [];
        public List<Check> Checks { get; set; } = [];

        public record Cash(int CashDeskId, decimal Amount, string Description);
        public record PosTransaction(int PosId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description);
        public record BankTransfer(int BankAccountId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description);
        public record Discount(decimal Amount, string Description);
        public record Check(int CashDeskId, short BankId, string Number, string SecondaryNumber, string Serial, string BranchTitle, string BranchCode, 
            string AccountNumber, string AccountOwner, DateOnly DueDate, decimal Amount, string Description);
    }

    public class CreateReceiptCommandHandler : ApplicationCommandHandler<CreateReceiptCommand, long>
    {
        private readonly IReceiptsRepository receiptsRepository;
        private readonly IReceivableChecksRepository receivableCheckRepository;

        public CreateReceiptCommandHandler(IReceiptsRepository receiptsRepository,
            IReceivableChecksRepository receivableCheckRepository)
        {
            this.receiptsRepository = receiptsRepository;
            this.receivableCheckRepository = receivableCheckRepository;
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
                FiscalPeriodId, command.IsOpening, command.Description);

            AddCashes(command, receipt);

            AddPosTransactions(command, receipt);

            AddBankTransfers(command, receipt);

            AddDiscounts(command, receipt);

            await AddChecksAsync(command, receipt, cancellationToken);

            receipt.FinalizeCreation();

            await receiptsRepository.AddAsync(receipt, cancellationToken);

            return id;
        }

        private void AddCashes(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.Cashes)
                receipt.AddCash(item.CashDeskId, item.Amount, item.Description);
        }

        private void AddPosTransactions(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.PosTransactions)
                receipt.AddPosTransaction(item.PosId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description);
        }

        private void AddBankTransfers(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.BankTransfers)
                receipt.AddBankTransfer(item.BankAccountId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description);
        }

        private void AddDiscounts(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.Discounts)
                receipt.AddDiscount(item.Amount, item.Description);
        }

        private async Task AddChecksAsync(CreateReceiptCommand command, Receipt receipt, CancellationToken cancellationToken)
        {
            foreach (var item in command.Checks) 
            {
                var id = await receivableCheckRepository.GenerateNextIdAsync(cancellationToken);

                var receivableCheck = new ReceivableCheck(id, receipt.Id, receipt.PartyId, item.CashDeskId, item.BankId, item.Number, 
                    item.SecondaryNumber, item.Serial, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner, 
                    item.DueDate, receipt.IssueDate, item.Amount, item.Description);

                await receivableCheckRepository.AddAsync(receivableCheck);

                receipt.AddCheck(id, item.CashDeskId, item.Amount, item.Description);
            }
        }
    }
}
