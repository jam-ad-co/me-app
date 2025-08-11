using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptCashLine : Entity<long>
    {
        public const int DescriptionMaxLength = 1024;

        private ReceiptCashLine()
        {
        }

        public ReceiptCashLine(long receiptId, int cashDeskId, decimal amount, string description)
        {
            ReceiptId = receiptId;
            CashDeskId = cashDeskId;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public int CashDeskId { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(int cashDeskId, decimal amount, string description)
        {
            CashDeskId = cashDeskId;
            Amount = amount;
            Description = description;
        }
    }
}
