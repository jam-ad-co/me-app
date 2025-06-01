using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Payments
{
    public class PaymentChequeEndorsement : Entity<long>
    {
        private PaymentChequeEndorsement()
        { 
        }

        public PaymentChequeEndorsement(long paymentId, long receivableChequeId, decimal amount, string description)
        {
            PaymentId = paymentId;
            ReceivableChequeId = receivableChequeId;
            Amount = amount;
            Description = description;
        }

        public long PaymentId { get; private set; }
        public long ReceivableChequeId { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(long receivableChequeId, decimal amount, string description)
        {
            ReceivableChequeId = receivableChequeId;
            Amount = amount;
            Description = description;
        }
    }
}
