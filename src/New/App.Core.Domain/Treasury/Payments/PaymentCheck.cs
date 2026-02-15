using App.Core.Domain.Treasury.PayableChecks;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Payments
{
    public class PaymentCheck : Entity<long> 
    {
        private PaymentCheck()
        {
        }

        public PaymentCheck(PayableCheck check)
        {
            PayableCheckId = check.Id;
            Amount = check.Amount;
        }

        public long PaymentId { get; private set; }
        public long PayableCheckId { get; private set; }
        public decimal Amount { get; private set; }

        public void Update(PayableCheck check)
        {
            Amount = check.Amount;
        }
    }


}
