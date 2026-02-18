using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Payments
{
    public class PaymentCash : Entity<long> 
    {
        public const int DescriptionMaxLenght = 1024;

        private PaymentCash()
        {
        }

        public PaymentCash(int cashDeskId, decimal amount, string description)
        {
            CashDeskId = cashDeskId;
            Amount = amount;
            Description = description;
        }

        public long PaymentId { get; private set; }
        public int CashDeskId { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get;  private set; }

        public void Update(int cashDeskId, decimal amount, string description)
        {
            CashDeskId = cashDeskId;
            Amount = amount;
            Description = description;
        }
    }
}
