using App.Core.Domain.Entites;
using App.Framework.Domain.Entities;
using App.Framework.Validation.Throw;

namespace App.Core.Domain.Treasury.ReceivableCheques
{
    public class ReceivableCheque : AuditableVersionedApplicationAggregateRoot<ReceivableCheque, long>
    {
        public const int NumberMaxLength = 64;
        public const int SerialMaxLength = 64;
        public const int SecondaryMaxLength = 64;
        public const int BranchTitleMaxLength = 256;
        public const int BranchCodeMaxLength = 64;
        public const int AccountNumberMaxLength = 64;
        public const int AccountOwnerMaxLength = 256;
        public const int DescriptionMaxLength = 1024;


        private List<ReceivableChequeStateHistory> stateHistories = [];

        private ReceivableCheque()
        {
        }

        public ReceivableCheque(long id, short subsidiaryAccountId, int cashBoxId, int partyId, short bankId, string number, string serial, 
            string secondaryNumber, string branchTitle, string branchCode, string accountNumber, string accountOwner, 
            DateOnly dueDate, decimal amount, string description)
        {
            SubsidiaryAccountId = subsidiaryAccountId;
            CashBoxId = cashBoxId;
            PartyId = partyId;
            BankId = bankId;
            Number = number;
            Serial = serial;
            SecondaryNumber = secondaryNumber;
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

        public short SubsidiaryAccountId { get; private set; }
        public int DetailedAccountId { get; private set; }
        public int CashBoxId { get; private set; }
        public int PartyId { get; private set; }
        public short BankId { get; private set; }
        public string Number { get; private set; }
        public string Serial { get; private set; }
        public string SecondaryNumber { get; private set; }
        public string BranchTitle { get; private set; }
        public string BranchCode { get; private set; }
        public string AccountNumber { get; private set; }
        public string AccountOwner { get; private set; }
        public DateOnly DueDate { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }
        public ReceivableChequeState State { get; private set; }

        public IReadOnlyList<ReceivableChequeStateHistory> StateHistories => stateHistories;

        public void Update(short subsidiaryAccountId, int cashBoxId, int partyId, short bankId, string number, string serial,
            string secondaryNumber, string branchTitle, string branchCode, string accountNumber, string accountOwner,
            DateOnly dueDate, decimal amount, string description)
        {
            CanManipulate().IfFalse()
                .Throw(ReceivableChequeExceptions.InvalidChequeStateOperationException(this));

            SubsidiaryAccountId = subsidiaryAccountId;
            CashBoxId = cashBoxId;
            PartyId = partyId;
            BankId = bankId;
            Number = number;
            Serial = serial;
            SecondaryNumber = secondaryNumber;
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
            RaiseDeletedEvent();
        }

        public bool CanManipulate() 
        {
            return State == ReceivableChequeState.Received;
        }

        public bool CanEndorse() 
        {
            return State == ReceivableChequeState.Received;
        }

        public bool CanDeposit()
        {
            return State == ReceivableChequeState.Received;
        }

        public bool CanCollect()
        {
            return State == ReceivableChequeState.Received 
                || State == ReceivableChequeState.Deposited;
        }

        public bool CanProtest()
        {
            return State == ReceivableChequeState.Received
                || State == ReceivableChequeState.Deposited;
        }

        public bool CanReturn()
        {
            return State == ReceivableChequeState.Received
                || State == ReceivableChequeState.Protested;
        }

        public void Deposit(short subsidiaryAccountId, int detailedAccountId, string description, long referenceId, DateOnly date)
        {
            CanDeposit().IfFalse()
                .Throw(ReceivableChequeExceptions.InvalidChequeStateOperationException(this));

            UpdateState(ReceivableChequeState.Deposited, subsidiaryAccountId, detailedAccountId, description);
        }

        public void Endorse(short subsidiaryAccountId, int detailedAccountId, string description, long referenceId, DateOnly date) 
        {
            CanEndorse().IfFalse()
                .Throw(ReceivableChequeExceptions.InvalidChequeStateOperationException(this));

            UpdateState(ReceivableChequeState.Endorsed, subsidiaryAccountId, detailedAccountId, description);
        }

        public void Collect(short subsidiaryAccountId, int detailedAccountId, string description, long referenceId, DateOnly date)
        {
            CanCollect().IfFalse()
                .Throw(ReceivableChequeExceptions.InvalidChequeStateOperationException(this));

            UpdateState(ReceivableChequeState.Collected, subsidiaryAccountId, detailedAccountId, description);
        }

        public void Protest(short subsidiaryAccountId, int detailedAccountId, string description, long referenceId, DateOnly date)
        {
            CanProtest().IfFalse()
                .Throw(ReceivableChequeExceptions.InvalidChequeStateOperationException(this));

            UpdateState(ReceivableChequeState.Protested, subsidiaryAccountId, detailedAccountId, description);
        }

        public void Return(short subsidiaryAccountId, int detailedAccountId, string description, long referenceId, DateOnly date)
        {
            CanReturn().IfFalse()
                .Throw(ReceivableChequeExceptions.InvalidChequeStateOperationException(this));

            UpdateState(ReceivableChequeState.Returned, subsidiaryAccountId, detailedAccountId, description);
        }

        private void UpdateState(ReceivableChequeState state, short subsidiaryAccountId,
            int detailedAccountId, string description) 
        {
            SubsidiaryAccountId = subsidiaryAccountId;
            DetailedAccountId = detailedAccountId;
            State = state;

            var history = new ReceivableChequeStateHistory(Id, State, SubsidiaryAccountId, DetailedAccountId, description);
            stateHistories.Add(history);
        }
    }

    public class ReceivableChequeStateHistory : Entity<long>
    {
        private ReceivableChequeStateHistory()
        {
        }

        public ReceivableChequeStateHistory(long receivableChequeId, ReceivableChequeState state, short subsidiaryAccountId, 
            int detailedAccountId, string description)
        {
            ReceivableChequeId = receivableChequeId;
            State = state;
            SubsidiaryAccountId = subsidiaryAccountId;
            DetailedAccountId = detailedAccountId;
            Description = description;
        }

        public long ReceivableChequeId { get; set; }
        public ReceivableChequeState State { get; set; }
        public short SubsidiaryAccountId { get; private set; }
        public int DetailedAccountId { get; private set; }
        public string Description { get; set; }
    }
}
