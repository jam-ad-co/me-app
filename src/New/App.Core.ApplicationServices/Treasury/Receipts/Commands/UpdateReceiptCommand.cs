using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;

namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
{
    public class UpdateReceiptCommand : ICommand
    {
        public UpdateReceiptCommand(long id, long number, string secondaryNumber, int partyId, DateOnly issueDate, string description, int version, 
            List<Cash> cashes = null, List<PosTransaction> posTransactions = null, List<BankTransfer> bankTransfers = null,
            List<Discount> discounts = null, List<Cheque> cheques = null)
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
            Cheques = cheques ?? [];
        }

        public long Id { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public int Version { get; set; }

        public List<Cash> CashLines { get; set; } = [];
        public List<PosTransaction> PosLines { get; set; } = [];
        public List<BankTransfer> BankTransferLines { get; set; } = [];
        public List<Discount> DiscountLines { get; set; } = [];
        public List<Cheque> Cheques { get; set; } = [];

        public record Cash(long Id, int CashDeskId, decimal Amount, string Description, ChangeType ChangeType);
        public record PosTransaction(long Id, int PosId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description, ChangeType ChangeType);
        public record BankTransfer(long Id, int BankAccountId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description, ChangeType ChangeType);
        public record Discount(long Id, decimal Amount, string Description, ChangeType ChangeType);
        public record Cheque(long Id, short BankId, string Number, string SecondaryNumber, string Serial, string BranchTitle, string BranchCode, 
            string AccountNumber, string AccountOwner, DateOnly DueDate, decimal Amount, string Description, ChangeType ChangeType);
    }

    public class UpdateReceiptCommandHandler : ApplicationCommandHandler<UpdateReceiptCommand>
    {
        private readonly IReceiptsRepository receiptsRepository;
        private readonly IReceivableChequeRepository receivableChequeRepository;

        public UpdateReceiptCommandHandler(IReceiptsRepository receiptsRepository,
            IReceivableChequeRepository receivableChequeRepository)
        {
            this.receiptsRepository = receiptsRepository;
            this.receivableChequeRepository = receivableChequeRepository;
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

            UpdateCashes(command, receipt);

            UpdatePosTransactions(command, receipt);

            UpdateBankTransfers(command, receipt);

            UpdateDiscounts(command, receipt);

            await UpdateChequesAsync(command, receipt, cancellationToken);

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

        private async Task UpdateChequesAsync(UpdateReceiptCommand command, Receipt receipt, CancellationToken cancellationToken)
        {
            foreach (var item in command.Cheques)
            {
                if (item.ChangeType == ChangeType.Added)
                {
                    var id = await receivableChequeRepository.GenerateNextIdAsync(cancellationToken);

                    var receivableCheque = new ReceivableCheque(id, receipt.PartyId, item.BankId, item.Number, item.SecondaryNumber,
                        item.Serial, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner, item.DueDate, item.Amount,
                        item.Description);

                    await receivableChequeRepository.AddAsync(receivableCheque);

                    receipt.AddCheque(id, item.Amount, item.Description);
                }
                else if (item.ChangeType == ChangeType.Updated)
                {
                    var receiptCheque = receipt.Cheques.FirstOrDefault(x => x.Id == item.Id);
                    var receivableCheque = await receivableChequeRepository.GetAsync(receiptCheque.ReceivableChequeId, cancellationToken);

                    receivableCheque.Update(receipt.PartyId, item.BankId, item.Number, item.SecondaryNumber, item.Serial, item.BranchTitle,
                        item.BranchCode, item.AccountNumber, item.AccountOwner, item.DueDate, item.Amount, item.Description);

                    await receivableChequeRepository.UpdateAsync(receivableCheque, cancellationToken);

                    receipt.UpdateCheque(item.Id, item.Amount, item.Description);

                }
                else if (item.ChangeType == ChangeType.Deleted)
                {
                    var receiptCheque = receipt.Cheques.FirstOrDefault(x => x.Id == item.Id);
                    var receivableCheque = await receivableChequeRepository.GetAsync(receiptCheque.ReceivableChequeId, cancellationToken);

                    receivableCheque.Delete();
                    await receivableChequeRepository.RemoveAsync(receivableCheque, cancellationToken);

                    receipt.DeleteCheque(item.Id);
                }
            }
        }
    }
}
