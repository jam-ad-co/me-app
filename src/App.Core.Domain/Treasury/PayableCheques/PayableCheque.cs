using App.Core.Domain.Entites;

namespace App.Core.Domain.Treasury.PayableCheques
{
    public class PayableCheque : AuditableVersionedApplicationAggregateRoot<PayableCheque, long>
    {
        private PayableCheque()
        {
        }

        public PayableCheque(long id, long paymentId, int partyId, short bankAccountId, string number, string serial, 
            DateOnly dueDate, decimal amount, string description)
        {
            Id = id;
            PaymentId = paymentId;
            PartyId = partyId;
            BankAccountId = bankAccountId;
            Number = number;
            Serial = serial;
            DueDate = dueDate;
            Amount = amount;
            Status = PayableChequeStatus.New;
            Description = description;

            RaiseCreatedEvent();
        }

        public long PaymentId { get; private set; }
        public int PartyId { get; private set; }
        public short BankAccountId { get; private set; }
        public string Number { get; private set; }
        public string Serial { get; private set; }
        public DateOnly DueDate { get; private set; }
        public decimal Amount { get; private set; }
        public PayableChequeStatus Status { get; private set; }
        public string Description { get; private set; }

        public void Update(int partyId, short bankAccountId, string number, string serial, DateOnly dueDate, decimal amount, string description)
        {
            PartyId = partyId;
            BankAccountId = bankAccountId;
            Number = number;
            Serial = serial;
            DueDate = dueDate;
            Amount = amount;
            Status = PayableChequeStatus.New;
            Description = description;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }

        public bool CanManipulate()
        {
            return Status == PayableChequeStatus.New;
        }
    }
}
