using App.Core.Domain.Entites;
using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.TransactionHistories
{
    public class TransactionHistory : ApplicationAggregateRoot<TransactionHistory, long>
    {
        private TransactionHistory()
        {
        }

        public TransactionHistory(long id, int detailedAccountId, DocumentType documentType, long documentId, long documentNumber, 
            string documentDescription, DateOnly date, decimal debit, decimal credit, short financialPeriodId)
        {
            if (credit != 0 && debit != 0)
                throw BusinessException.Create("بدهکار و بستانکار همزمان نمی تواند مقدار داشته باشد.");

            Id = id;
            DetailedAccountId = detailedAccountId;
            DocumentType = documentType;
            DocumentId = documentId;
            DocumentNumber = documentNumber;
            DocumentDescription = documentDescription;
            Date = date;
            Debit = debit;
            Credit = credit;
            FinancialPeriodId = financialPeriodId;
            CreatedAt = DateTime.Now;
            ModifiedAt = DateTime.Now;

            RaiseCreatedEvent();
        }

        public int DetailedAccountId { get; private set; }
        public DocumentType DocumentType { get; private set; }
        public long DocumentId { get; private set; }
        public long DocumentNumber { get; set; }
        public string DocumentDescription { get; private set; }
        public DateOnly Date { get; private set; }
        public decimal Debit { get; private set; }
        public decimal Credit { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ModifiedAt { get; private set; }

        public void Update(int detailedAccountId, DateOnly date, string documentDescription, decimal debit, decimal credit)
        {
            if (credit != 0 && debit != 0)
                throw BusinessException.Create("بدهکار و بستانکار همزمان نمی تواند مقدار داشته باشد.");

            DetailedAccountId = detailedAccountId;
            DocumentDescription = documentDescription;
            Date = date;
            Debit = debit;
            Credit = credit;
            ModifiedAt = DateTime.Now;

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }

    public enum DocumentType 
    {
        Opening = 1,
        Receipt = 2,
        ReceiptCash = 3,
    }
}
