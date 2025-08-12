using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptBankTransferLine : Entity<long>
    {
        public const int ReferenceNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private ReceiptBankTransferLine()
        {
        }

        public ReceiptBankTransferLine(long receiptId, int bankAccountId, DateOnly issueDate, string referenceNumber, decimal amount, string description)
        {
            ReceiptId = receiptId;
            BankAccountId = bankAccountId;
            IssueDate = issueDate;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public int BankAccountId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public string ReferenceNumber { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(int bankAccountId, DateOnly issueDate, string referenceNumber, decimal amount, string description)
        {
            BankAccountId = bankAccountId;
            IssueDate = issueDate;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }
    }
}
