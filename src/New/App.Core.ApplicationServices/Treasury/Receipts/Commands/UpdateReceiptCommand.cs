using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Treasury.ReceivableChecks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;

namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
{
    public class UpdateReceiptCommand : ICommand
    {
        public UpdateReceiptCommand(long id, long number, string secondaryNumber, int partyId, DateOnly issueDate, string description, int? version, 
            List<Cash> cashes = null, List<PosTransaction> posTransactions = null, List<BankTransfer> bankTransfers = null,
            List<Discount> discounts = null, List<Check> Checks = null)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            Description = description;
            Version = version;
            CashLines = cashes ?? [];
            PosLines = posTransactions ?? [];
            BankTransferLines = bankTransfers ?? [];    
            DiscountLines = discounts ?? [];
            Checks = Checks ?? [];
        }

        public long Id { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public int? Version { get; set; }

        public List<Cash> CashLines { get; set; } = [];
        public List<PosTransaction> PosLines { get; set; } = [];
        public List<BankTransfer> BankTransferLines { get; set; } = [];
        public List<Discount> DiscountLines { get; set; } = [];
        public List<Check> Checks { get; set; } = [];

        public record Cash(long Id, int CashDeskId, decimal Amount, string Description, ChangeType ChangeType);
        public record PosTransaction(long Id, int PosId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description, ChangeType ChangeType);
        public record BankTransfer(long Id, int BankAccountId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description, ChangeType ChangeType);
        public record Discount(long Id, decimal Amount, string Description, ChangeType ChangeType);
        public record Check(long Id, int CashDeskId, short BankId, string Number, string SecondaryNumber, string Serial, string BranchTitle, string BranchCode, 
            string AccountNumber, string AccountOwner, DateOnly DueDate, decimal Amount, string Description, ChangeType ChangeType);
    }

    public class UpdateReceiptCommandHandler : ApplicationCommandHandler<UpdateReceiptCommand>
    {
        private readonly IReceiptsRepository receiptsRepository;
        private readonly IReceivableChecksRepository receivableCheckRepository;

        public UpdateReceiptCommandHandler(IReceiptsRepository receiptsRepository,
            IReceivableChecksRepository receivableCheckRepository)
        {
            this.receiptsRepository = receiptsRepository;
            this.receivableCheckRepository = receivableCheckRepository;
        }

        public async override Task HandleAsync(UpdateReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var receipt = await receiptsRepository.GetByIdAsync(command.Id, cancellationToken);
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

            UpdateCashes(command, receipt);

            UpdatePosTransactions(command, receipt);

            UpdateBankTransfers(command, receipt);

            UpdateDiscounts(command, receipt);

            await UpdateChecksAsync(command, receipt, cancellationToken);

            receipt.FinalizeUpdate();

            await receiptsRepository.UpdateAsync(receipt, cancellationToken);
        }

        private void UpdateCashes(UpdateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.CashLines)
            {
                if (item.ChangeType == ChangeType.Added)
                {
                    receipt.AddCash(item.CashDeskId, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Updated)
                {
                    receipt.UpdateCash(item.Id, item.CashDeskId, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Deleted)
                {
                    receipt.DeleteCash(item.Id);
                }
            }
        }

        private void UpdatePosTransactions(UpdateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.PosLines)
            {
                if (item.ChangeType == ChangeType.Added)
                {
                    receipt.AddPosTransaction(item.PosId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Updated)
                {
                    receipt.UpdatePosTransaction(item.Id, item.PosId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Deleted)
                {
                    receipt.DeletePosTransaction(item.Id);
                }
            }
        }

        private void UpdateBankTransfers(UpdateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.BankTransferLines)
            {
                if (item.ChangeType == ChangeType.Added)
                {
                    receipt.AddBankTransfer(item.BankAccountId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Updated)
                {
                    receipt.UpdateBankTransfer(item.Id, item.BankAccountId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Deleted)
                {
                    receipt.DeletePosTransaction(item.Id);
                }
            }
        }

        private void UpdateDiscounts(UpdateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.DiscountLines)
            {
                if (item.ChangeType == ChangeType.Added)
                {
                    receipt.AddDiscount(item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Updated)
                {
                    receipt.UpdateDiscount(item.Id, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Deleted)
                {
                    receipt.DeletePosTransaction(item.Id);
                }
            }
        }

        private async Task UpdateChecksAsync(UpdateReceiptCommand command, Receipt receipt, CancellationToken cancellationToken)
        {
            foreach (var item in command.Checks)
            {
                if (item.ChangeType == ChangeType.Added)
                {
                    var id = await receivableCheckRepository.GenerateNextIdAsync(cancellationToken);

                    var receivableCheck = new ReceivableCheck(id, receipt.Id, receipt.PartyId, item.CashDeskId, item.BankId, item.Number, 
                        item.SecondaryNumber, item.Serial, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner, 
                        item.DueDate, receipt.IssueDate, item.Amount,item.Description);

                    await receivableCheckRepository.AddAsync(receivableCheck);

                    receipt.AddCheck(id, item.CashDeskId, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Updated)
                {
                    var receiptCheck = receipt.Checks.FirstOrDefault(x => x.Id == item.Id);
                    var receivableCheck = await receivableCheckRepository.GetByIdAsync(receiptCheck.ReceivableCheckId, cancellationToken);

                    receivableCheck.Update(receipt.PartyId, item.CashDeskId, item.BankId, item.Number, item.SecondaryNumber, item.Serial, item.BranchTitle,
                        item.BranchCode, item.AccountNumber, item.AccountOwner, item.DueDate, receipt.IssueDate, item.Amount, item.Description);

                    await receivableCheckRepository.UpdateAsync(receivableCheck, cancellationToken);

                    receipt.UpdateCheck(item.Id, item.CashDeskId, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Deleted)
                {
                    var receiptCheck = receipt.Checks.FirstOrDefault(x => x.Id == item.Id);
                    var receivableCheck = await receivableCheckRepository.GetByIdAsync(receiptCheck.ReceivableCheckId, cancellationToken);

                    receivableCheck.Delete();
                    await receivableCheckRepository.RemoveAsync(receivableCheck, cancellationToken);

                    receipt.DeleteCheck(item.Id);
                }
            }
        }
    }
}
