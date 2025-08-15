using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptCheck : Entity<long> 
    {
        public const int DescriptionMaxLength = 1024;

        private ReceiptCheck()
        {
        }

        public ReceiptCheck(long receiptId, int cashDeskId, long receivableCheckId, decimal amount, string description)
        {
            ReceiptId = receiptId;
            CashDeskId = cashDeskId;
            ReceivableCheckId = receivableCheckId;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public int CashDeskId { get; private set; }
        public long ReceivableCheckId { get; private set; }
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
