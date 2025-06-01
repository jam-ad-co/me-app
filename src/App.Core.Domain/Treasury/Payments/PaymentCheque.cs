using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Payments
{
    public class PaymentCheque : Entity<long>
    {
        private PaymentCheque()
        { 
        }

        public PaymentCheque(long paymentId, long payableChequeId, short operationId, short subsidiaryAccountId, 
            short bankAccountId, string number, string serial, DateOnly dueDate, decimal amount, string description)
        {
            PaymentId = paymentId;
            PayableChequeId = payableChequeId;
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            BankAccountId = bankAccountId;
            Number = number;
            Serial = serial;
            DueDate = dueDate;
            Amount = amount;
            Description = description;
        }

        public long PaymentId { get; private set; }
        public long PayableChequeId { get; private set; }
        public short OperationId { get; private set; }
        public short SubsidiaryAccountId { get; private set; }
        public short BankAccountId { get; private set; }
        public string Number { get; private set; }
        public string Serial { get; private set; }
        public DateOnly DueDate { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(short operationId, short subsidiaryAccountId,
            short bankAccountId, string number, string serial, DateOnly dueDate, decimal amount, string description)
        {
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            BankAccountId = bankAccountId;
            Number = number;
            Serial = serial;
            DueDate = dueDate;
            Amount = amount;
            Description = description;
        }
    }
}
