using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptPosTransaction : Entity<long> 
    {
        public const int ReferenceNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private ReceiptPosTransaction()
        { 
        }

        public ReceiptPosTransaction(long receiptId, int posId, DateOnly issueDate, string referenceNumber, decimal amount, string description)
        {
            ReceiptId = receiptId;
            PosId = posId;
            IssueDate = issueDate;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public int PosId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public string ReferenceNumber { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(int posId, DateOnly issueDate, string referenceNumber, decimal amount, string description)
        {
            PosId = posId;
            IssueDate = issueDate;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }
    }
}
