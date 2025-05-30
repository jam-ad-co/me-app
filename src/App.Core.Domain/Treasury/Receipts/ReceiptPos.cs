using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptPos : Entity<long>
    {
        public const int ReferenceNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private ReceiptPos()
        {
        }

        public ReceiptPos(long receiptId, short operationId, short subsidiaryAccountId, int posId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        {
            ReceiptId = receiptId;
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            PosId = posId;
            Date = date;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public short OperationId { get; private set; }
        public short SubsidiaryAccountId { get; private set; }
        public int PosId { get; private set; }
        public DateOnly Date { get; private set; }
        public string ReferenceNumber { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(short operationId, short subsidiaryAccountId, int posId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        {
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            PosId = posId;
            Date = date;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }
    }
}