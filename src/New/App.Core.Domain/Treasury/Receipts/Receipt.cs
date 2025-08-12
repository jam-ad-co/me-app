using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.Receipts
{
    public class Receipt : ProcessableAuditableAggregateRoot<Receipt, long>, IHaveNumber
    {
        public const int SecondaryNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private List<ReceiptCash> cashes = [];
        private List<ReceiptPosTransaction> posTransactions = [];
        private List<ReceiptBankTransfer> bankTransfers = [];
        private List<ReceiptDiscount> discounts = [];
        private List<ReceiptCheque> cheques = [];

        public Receipt(long id, long number, string secondaryNumber, int partyId, DateOnly issueDate, 
            short fiscalPeriodId, string description)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            FiscalPeriodId = fiscalPeriodId;
            TotalAmount = 0;
            Description = description;
        }

        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public int PartyId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public short FiscalPeriodId { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string Description { get; private set; }

        public IReadOnlyCollection<ReceiptCash> Cashes => cashes;
        public IReadOnlyCollection<ReceiptPosTransaction> PosTransactions => posTransactions;
        public IReadOnlyCollection<ReceiptBankTransfer> BankTransfers => bankTransfers;
        public IReadOnlyCollection<ReceiptDiscount> Discounts => discounts;
        public IReadOnlyCollection<ReceiptCheque> Cheques => cheques;

        public void Update(long number, string secondaryNumber, int partyId, DateOnly issueDate, string description)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            PartyId = partyId;
            IssueDate = issueDate;
            TotalAmount = 0;
            Description = description;
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }

        public void AddCash(int cashDeskId, decimal amount, string description) 
        {
            var cash = new ReceiptCash(Id, cashDeskId, amount, description);

            cashes.Add(cash);

            RecalculateTotlaAmounts();
        }

        public void UpdateCash(long entryId, int cashDeskId, decimal amount, string description)
        {
            var cash = cashes.FirstOrDefault(x => x.Id == entryId);

            if (cash == null)
                return;

            cash.Update(cashDeskId, amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteCash(long entryId)
        {
            var cash = cashes.FirstOrDefault(x => x.Id == entryId);

            if (cash == null)
                return;

            cashes.Remove(cash);

            RecalculateTotlaAmounts();
        }

        public void AddPosTransaction(int posId, DateOnly issueDate, string referenceNumber, decimal amount, string description) 
        {
            var posTransaction = new ReceiptPosTransaction(Id, posId, issueDate, referenceNumber, amount, description);

            posTransactions.Add(posTransaction);

            RecalculateTotlaAmounts();
        }

        public void UpdatePosTransaction(long entryId, int posId, DateOnly issueDate, string referenceNumber, decimal amount, string description)
        {
            var posTransaction = posTransactions.FirstOrDefault(x => x.Id == entryId);

            if (posTransaction is null)
                return;

            posTransaction.Update(posId, issueDate, referenceNumber, amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeletePosTransaction(long entryId)
        {
            var posTransaction = posTransactions.FirstOrDefault(x => x.Id == entryId);

            if (posTransaction is null)
                return;

            posTransactions.Remove(posTransaction);

            RecalculateTotlaAmounts();
        }

        public void AddBankTransfer(int bankAccountId, DateOnly issueDate, string referenceNumber, decimal amount, string description) 
        {
            var bankTransfer = new ReceiptBankTransfer(Id, bankAccountId, issueDate, referenceNumber, amount, description);

            bankTransfers.Add(bankTransfer);

            RecalculateTotlaAmounts();
        }

        public void UpdateBankTransfer(long entryId, int bankAccountId, DateOnly issueDate, string referenceNumber, decimal amount, string description)
        {
            var bankTransfer = bankTransfers.FirstOrDefault(x => x.Id == entryId);

            if (bankTransfer is null)
                return;

            bankTransfer.Update(bankAccountId, issueDate, referenceNumber, amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteBankTransfer(long entryId)
        {
            var bankTransfer = bankTransfers.FirstOrDefault(x => x.Id == entryId);

            if (bankTransfer is null)
                return;
            
            bankTransfers.Remove(bankTransfer);

            RecalculateTotlaAmounts();
        }

        public void AddDiscount(decimal amount, string description) 
        {
            var discount = new ReceiptDiscount(Id, amount, description);    

            discounts.Add(discount);

            RecalculateTotlaAmounts();
        }

        public void UpdateDiscount(long entryId, decimal amount, string description)
        {
            var discount = discounts.FirstOrDefault(x => x.Id == entryId);

            if (discount is null)
                return;

            discount.Update(amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteDiscount(long entryId)
        {
            var discount = discounts.FirstOrDefault(x => x.Id == entryId);

            if (discount is null)
                return;

            discounts.Remove(discount);

            RecalculateTotlaAmounts();
        }

        public void AddCheque(long receivableChequeId, decimal amount, string description) 
        {
            var cheque = new ReceiptCheque(Id, receivableChequeId, amount, description);
            cheques.Add(cheque);

            RecalculateTotlaAmounts();
        }

        public void UpdateCheque(long entryId, decimal amount, string description)
        {
            var cheque = cheques.FirstOrDefault(x => x.Id == entryId);

            if (cheque is null)
                return;

            cheque.Update(amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteCheque(long entryId)
        {
            var cheque = cheques.FirstOrDefault(x => x.Id == entryId);

            if (cheque is null)
                return;

            cheques.Remove(cheque);

            RecalculateTotlaAmounts();
        }

        public void FinalizeCreation()
        {
            RaiseCreatedEvent();
        }

        public void FinalizeUpdate()
        {
            RaiseUpdatedEvent();
        }

        private void RecalculateTotlaAmounts()
        {
            var cashAmount = cashes.Sum(x => x.Amount);
            var posAmount = posTransactions.Sum(x => x.Amount);
            var bankTransferAmount = bankTransfers.Sum(x => x.Amount);
            var discountAmount = discounts.Sum(x => x.Amount);
            var chequeAmount = cheques.Sum(x => x.Amount);

            TotalAmount = cashAmount + posAmount + bankTransferAmount + discountAmount + chequeAmount;
        }
    }
}
