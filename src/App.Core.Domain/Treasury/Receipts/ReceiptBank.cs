using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptBank : Entity<long> 
    {
        private ReceiptBank()
        {
        }

        public ReceiptBank(long receiptId, short operationId, short subsidiaryAccountId, int bankId, DateOnly date, 
            string referenceNumber, decimal amount, string description)
        {
            ReceiptId = receiptId;
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            BankId = bankId;
            Date = date;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public short OperationId { get; private set; }
        public short SubsidiaryAccountId { get; private set; }
        public int BankId { get; private set; }
        public DateOnly Date { get; private set; }
        public string ReferenceNumber { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(short operationId, short subsidiaryAccountId, int bankId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        {
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            BankId = bankId;
            Date = date;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }
    }
}