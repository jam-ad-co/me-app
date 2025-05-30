using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptCash : Entity<long> 
    {
        public const int DescriptionMaxLength = 1024;

        private ReceiptCash()
        {
        }

        public ReceiptCash(long receiptId, short operationId, short subsidiaryAccountId, int cashBoxId, decimal amount, string description)
        {
            ReceiptId = receiptId;
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            CashBoxId = cashBoxId;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public short OperationId { get; private set; }
        public short SubsidiaryAccountId { get; private set; }
        public int CashBoxId { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(short operationId, short subsidiaryAccountId, int cashBoxId, decimal amount, string description)
        {
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            CashBoxId = cashBoxId;
            Amount = amount;
            Description = description;
        }
    }
}