using App.Core.Domain.Treasury.PayableChecks.Statuses;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.PayableChecks
{
    public class PayableCheckHistory : Entity<long>
    {
        private PayableCheckHistory()
        {
        }

        private PayableCheckHistory(PayableCheckStatus status, long? paymentId, long? payableCheckTransactionId)
        {
            Status = status;
            PaymentId = paymentId;
            PayableCheckTransactionId = payableCheckTransactionId;
        }

        public long PayableCheckId { get; private set; }
        public PayableCheckStatus Status { get; private set; }
        public long? PaymentId { get; private set; }
        public long? PayableCheckTransactionId { get; private set; }

        public static PayableCheckHistory CreatePaymentHistory(PayableCheckStatus status, long paymentId) 
        {
            return new(status, paymentId, null);
        }

        public static PayableCheckHistory CreateTransactionHistory(PayableCheckStatus status, long payableCheckTransactionId)
        {
            return new(status, null, payableCheckTransactionId);
        }
    }
}
