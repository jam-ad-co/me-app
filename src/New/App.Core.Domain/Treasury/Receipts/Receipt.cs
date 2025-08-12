using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.Receipts
{
    public class Receipt : ProcessableAuditableAggregateRoot<Receipt, long>, IHaveNumber
    {
        public const int SecondaryNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private List<ReceiptCashLine> cashLines = [];
        private List<ReceiptPosLine> posLines = [];
        private List<ReceiptBankTransferLine> bankTransferLines = [];
        private List<ReceiptDiscountLine> discountLines = [];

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

        public IReadOnlyCollection<ReceiptCashLine> CashLines => cashLines;
        public IReadOnlyCollection<ReceiptPosLine> PosLines => posLines;
        public IReadOnlyCollection<ReceiptBankTransferLine> BankTransferLines => bankTransferLines;
        public IReadOnlyCollection<ReceiptDiscountLine> DiscountLines => discountLines;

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

        public void AddCashLine(int cashDeskId, decimal amount, string description) 
        {
            var line = new ReceiptCashLine(Id, cashDeskId, amount, description);

            cashLines.Add(line);

            RecalculateTotlaAmounts();
        }

        public void UpdateCashLine(long lineId, int cashDeskId, decimal amount, string description)
        {
            var line = cashLines.FirstOrDefault(x => x.Id == lineId);

            if (line == null)
                return;

            line.Update(cashDeskId, amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteCashLine(long lineId)
        {
            var line = cashLines.FirstOrDefault(x => x.Id == lineId);

            if (line == null)
                return;

            cashLines.Remove(line);

            RecalculateTotlaAmounts();
        }

        public void AddPosLine(int posId, DateOnly issueDate, string referenceNumber, decimal amount, string description) 
        {
            var line = new ReceiptPosLine(Id, posId, issueDate, referenceNumber, amount, description);

            posLines.Add(line);

            RecalculateTotlaAmounts();
        }

        public void UpdatePosLine(long lineId, int posId, DateOnly issueDate, string referenceNumber, decimal amount, string description)
        {
            var line = posLines.FirstOrDefault(x => x.Id == lineId);

            if (line is null)
                return;

            line.Update(posId, issueDate, referenceNumber, amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeletePosLine(long lineId)
        {
            var line = posLines.FirstOrDefault(x => x.Id == lineId);

            if (line is null)
                return;

            posLines.Remove(line);

            RecalculateTotlaAmounts();
        }

        public void AddBankTransferLine(int bankAccountId, DateOnly issueDate, string referenceNumber, decimal amount, string description) 
        {
            var line = new ReceiptBankTransferLine(Id, bankAccountId, issueDate, referenceNumber, amount, description);

            bankTransferLines.Add(line);

            RecalculateTotlaAmounts();
        }

        public void UpdateBankTransferLine(long lineId, int bankAccountId, DateOnly issueDate, string referenceNumber, decimal amount, string description)
        {
            var line = bankTransferLines.FirstOrDefault(x => x.Id == lineId);

            if (line is null)
                return;

            line.Update(bankAccountId, issueDate, referenceNumber, amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteBankTransferLine(long lineId)
        {
            var line = bankTransferLines.FirstOrDefault(x => x.Id == lineId);

            if (line is null)
                return;
            
            bankTransferLines.Remove(line);

            RecalculateTotlaAmounts();
        }

        public void AddDiscountLine(decimal amount, string description) 
        {
            var line = new ReceiptDiscountLine(Id, amount, description);    

            discountLines.Add(line);

            RecalculateTotlaAmounts();
        }

        public void UpdateDiscountLine(long lineId, decimal amount, string description)
        {
            var line = discountLines.FirstOrDefault(x => x.Id == lineId);

            if (line is null)
                return;

            line.Update(amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteDiscountLine(long lineId)
        {
            var line = discountLines.FirstOrDefault(x => x.Id == lineId);

            if (line is null)
                return;

            discountLines.Remove(line);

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
            var cashAmount = cashLines.Sum(x => x.Amount);
            var posAmount = posLines.Sum(x => x.Amount);
            var bankTransferAmount = bankTransferLines.Sum(x => x.Amount);
            var discountAmount = discountLines.Sum(x => x.Amount);

            TotalAmount = cashAmount + posAmount + bankTransferAmount + discountAmount;
        }
    }
}
