using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.ReceivableCheques
{

    public class ReceivableCheque : VersionableAuditableApplicationAggregateRoot<ReceivableCheque, long>
    {
        public const int NumberMaxLength = 64;
        public const int SerialMaxLength = 64;
        public const int SecondaryMaxLength = 64;
        public const int BranchTitleMaxLength = 256;
        public const int BranchCodeMaxLength = 64;
        public const int AccountNumberMaxLength = 64;
        public const int AccountOwnerMaxLength = 256;
        public const int DescriptionMaxLength = 1024;

        public ReceivableCheque(long id, int partyId, short bankId, string number, string secondaryNumber, string serial, string branchTitle, 
            string branchCode, string accountNumber, string accountOwner, DateOnly dueDate, decimal amount, string description)
        {
            Id = id;
            PartyId = partyId;
            BankId = bankId;
            Number = number;
            SecondaryNumber = secondaryNumber;
            Serial = serial;
            BranchTitle = branchTitle;
            BranchCode = branchCode;
            AccountNumber = accountNumber;
            AccountOwner = accountOwner;
            DueDate = dueDate;
            Amount = amount;
            Description = description;

            State = ReceivableChequeState.Received;

            RaiseCreatedEvent();
        }

        public int PartyId { get; private set; }
        public short BankId { get; private set; }
        public string Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public string Serial { get; private set; }
        public string BranchTitle { get; private set; }
        public string BranchCode { get; private set; }
        public string AccountNumber { get; private set; }
        public string AccountOwner { get; private set; }
        public DateOnly DueDate { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public ReceivableChequeState State { get; private set; }

        public void Update(int partyId, short bankId, string number, string secondaryNumber, string serial, string branchTitle,
            string branchCode, string accountNumber, string accountOwner, DateOnly dueDate, decimal amount, string description)
        {
            if (State != ReceivableChequeState.Received)
                throw ReceivableChequeExceptions.ReceivableChequeInvalidStateException(Number);

            PartyId = partyId;
            BankId = bankId;
            Number = number;
            SecondaryNumber = secondaryNumber;
            Serial = serial;
            BranchTitle = branchTitle;
            BranchCode = branchCode;
            AccountNumber = accountNumber;
            AccountOwner = accountOwner;
            DueDate = dueDate;
            Amount = amount;
            Description = description;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            if (State != ReceivableChequeState.Received)
                throw ReceivableChequeExceptions.ReceivableChequeInvalidStateException(Number);

            RaiseDeletedEvent();
        }
    }
}
