using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Payments
{
    public class PaymentCashe : Entity<long> 
    {
        private PaymentCashe()
        { 
        }

        public PaymentCashe(long paymentId, short operationId, short subsidiaryAccountId, int cashBoxId, decimal amount, string description)
        {
            PaymentId = paymentId;
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            CashBoxId = cashBoxId;
            Amount = amount;
            Description = description;
        }

        public long PaymentId { get; private set; }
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
