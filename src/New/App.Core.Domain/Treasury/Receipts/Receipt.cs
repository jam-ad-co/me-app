using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.Receipts
{
    public class Receipt : ProcessableAuditableAggregateRoot<Receipt, long>, IHaveNumber
    {
        public const int SecondaryNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private List<ReceiptCashLine> cashLines = [];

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

        public IReadOnlyCollection<ReceiptCashLine> CashLines => cashLines;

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
            var totalAmount = cashLines.Sum(x => x.Amount);

            TotalAmount = totalAmount;
        }
    }
}
