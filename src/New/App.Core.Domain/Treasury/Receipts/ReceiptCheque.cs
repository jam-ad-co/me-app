using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptCheque : Entity<long> 
    {
        public const int DescriptionMaxLength = 1024;

        private ReceiptCheque()
        {
        }

        public ReceiptCheque(long receiptId, long receivableChequeId, decimal amount, string description)
        {
            ReceiptId = receiptId;
            ReceivableChequeId = receivableChequeId;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public long ReceivableChequeId { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(decimal amount, string description)
        {
            Amount = amount;
            Description = description;
        }
    }
}
