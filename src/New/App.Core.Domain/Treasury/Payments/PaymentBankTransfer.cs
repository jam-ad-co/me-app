using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Payments
{
    public class PaymentBankTransfer : Entity<long> 
    {
        public const int ReferenceNumberMaxLenght = 64;
        public const int DescriptionMaxLenght = 1024;

        private PaymentBankTransfer()
        {
        }

        public PaymentBankTransfer(int bankAccountId, string referenceNumber, DateOnly issueDate, 
            decimal amount, string description)
        {
            BankAccountId = bankAccountId;
            ReferenceNumber = referenceNumber;
            IssueDate = issueDate;
            Amount = amount;
            Description = description;
        }

        public long PaymentId { get; private set; }
        public int BankAccountId { get; private set; }
        public string ReferenceNumber { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(int bankAccountId, string referenceNumber, DateOnly issueDate,
            decimal amount, string description)
        {
            BankAccountId = bankAccountId;
            ReferenceNumber = referenceNumber;
            IssueDate = issueDate;
            Amount = amount;
            Description = description;
        }
    }
}
