using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptBank : Entity<long> 
    {
        public const int ReferenceNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private ReceiptBank()
        {
        }

        public ReceiptBank(long receiptId, short operationId, short subsidiaryAccountId, int bankAccountId, DateOnly date, 
            string referenceNumber, decimal amount, string description)
        {
            ReceiptId = receiptId;
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            BankAccountId = bankAccountId;
            Date = date;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public short OperationId { get; private set; }
        public short SubsidiaryAccountId { get; private set; }
        public int BankAccountId { get; private set; }
        public DateOnly Date { get; private set; }
        public string ReferenceNumber { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(short operationId, short subsidiaryAccountId, int bankAccountId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        {
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            BankAccountId = bankAccountId;
            Date = date;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }
    }
}