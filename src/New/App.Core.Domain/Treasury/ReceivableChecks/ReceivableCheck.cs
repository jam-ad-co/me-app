using App.Framework.Validation.Throw;
using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.ReceivableChecks
{
    public class ReceivableCheck : VersionableAuditableApplicationAggregateRoot<ReceivableCheck, long>
    {
        public const int NumberMaxLength = 64;
        public const int SerialMaxLength = 64;
        public const int SecondaryMaxLength = 64;
        public const int BranchTitleMaxLength = 256;
        public const int BranchCodeMaxLength = 64;
        public const int AccountNumberMaxLength = 64;
        public const int AccountOwnerMaxLength = 256;
        public const int DescriptionMaxLength = 1024;

        private List<ReceivableCheckHistory> histories = [];

        private ReceivableCheck()
        {
        }

        public ReceivableCheck(long id, long receiptId, int partyId, int cashDeskId, short bankId, string number, string secondaryNumber, string serial, string branchTitle,
            string branchCode, string accountNumber, string accountOwner, DateOnly dueDate, DateOnly issueDate, decimal amount, string description)
        {
            Id = id;
            ReceiptId = receiptId;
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

            State = ReceivableCheckState.Received;
            StateIssueDate = issueDate;
            StateNodeId = cashDeskId;

            histories.Add(ReceivableCheckHistory.CreateForReceipt(Id, StateNodeId, State, StateIssueDate, ReceiptId));

            RaiseCreatedEvent();
        }

        public long ReceiptId { get; private set; }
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
        public ReceivableCheckState State { get; private set; }
        public int StateNodeId { get; private set; }
        public DateOnly StateIssueDate { get; private set; }

        public IReadOnlyCollection<ReceivableCheckHistory> Histories => histories;
        public ReceivableCheckHistory CurrentState => histories.MaxBy(x => x.Id);

        public void Update(int partyId, int cashDeskId, short bankId, string number, string secondaryNumber, string serial, string branchTitle,
            string branchCode, string accountNumber, string accountOwner, DateOnly dueDate, DateOnly issueDate, decimal amount, string description)
        {
            var isAllowed = State == ReceivableCheckState.Received && CurrentState.ReferenceType == ReferenceType.Receipt;
            isAllowed.IfFalse().Throw(ReceivableCheckExceptions.InvalidOperationException(Number));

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

            StateIssueDate = issueDate;
            StateNodeId = cashDeskId;

            CurrentState.Update(StateNodeId, StateIssueDate);

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            var isAllowed = State == ReceivableCheckState.Received && CurrentState.ReferenceType == ReferenceType.Receipt;
            isAllowed.IfFalse().Throw(ReceivableCheckExceptions.InvalidOperationException(Number));

            RaiseDeletedEvent();
        }

        public void Deposit(long receivableCheckTransactionId, int nodeId, DateOnly issueDate)
        {
            var isAllowed = State == ReceivableCheckState.Received;
            isAllowed.IfFalse().Throw(ReceivableCheckExceptions.InvalidOperationException(Number));

            ChangeStateByTransaction(ReceivableCheckState.Deposited, nodeId, issueDate, receivableCheckTransactionId);

            RaiseUpdatedEvent();
        }

        public void Clear(long receivableCheckTransactionId, int nodeId, DateOnly issueDate)
        {
            var isAllowed = State == ReceivableCheckState.Received || State == ReceivableCheckState.Deposited;
            isAllowed.IfFalse().Throw(ReceivableCheckExceptions.InvalidOperationException(Number));

            ChangeStateByTransaction(ReceivableCheckState.Cleared, nodeId, issueDate, receivableCheckTransactionId);

            RaiseUpdatedEvent();
        }

        public void Dishonor(long receivableCheckTransactionId, int nodeId, DateOnly issueDate)
        {
            var isAllowed = State == ReceivableCheckState.Received || State == ReceivableCheckState.Deposited;
            isAllowed.IfFalse().Throw(ReceivableCheckExceptions.InvalidOperationException(Number));

            ChangeStateByTransaction(ReceivableCheckState.Dishonored, nodeId, issueDate, receivableCheckTransactionId);

            RaiseUpdatedEvent();
        }

        public void Endorse(long receivableCheckTransactionId, int nodeId, DateOnly issueDate)
        {
            var isAllowed = State == ReceivableCheckState.Received;
            isAllowed.IfFalse().Throw(ReceivableCheckExceptions.InvalidOperationException(Number));

            ChangeStateByTransaction(ReceivableCheckState.Endorsed, nodeId, issueDate, receivableCheckTransactionId);

            RaiseUpdatedEvent();
        }

        public void Return(long receivableCheckTransactionId, DateOnly issueDate)
        {
            var isAllowed = State == ReceivableCheckState.Received || State == ReceivableCheckState.Dishonored;
            isAllowed.IfFalse().Throw(ReceivableCheckExceptions.InvalidOperationException(Number));

            ChangeStateByTransaction(ReceivableCheckState.Returned, PartyId, issueDate, receivableCheckTransactionId);

            RaiseUpdatedEvent();
        }

        public void ReturnEndorsement(long receivableCheckTransactionId, int nodeId, DateOnly issueDate)
        {
            var isAllowed = State == ReceivableCheckState.Endorsed;
            isAllowed.IfFalse().Throw(ReceivableCheckExceptions.InvalidOperationException(Number));

            ChangeStateByTransaction(ReceivableCheckState.Received, nodeId, issueDate, receivableCheckTransactionId);

            RaiseUpdatedEvent();
        }

        public void RemoveTransaction(long receivableCheckTransactionId)
        {
            var isAllowed = CurrentState.ReferenceId == receivableCheckTransactionId
                && CurrentState.ReferenceType == ReferenceType.ReceivableCheckTransaction;

            isAllowed.IfFalse().Throw(ReceivableCheckExceptions.InvalidOperationException(Number));

            histories.Remove(CurrentState);

            State = CurrentState.State;
            StateNodeId = CurrentState.NodeId;
            StateIssueDate = CurrentState.IssueDate;

            RaiseUpdatedEvent();
        }

        public void ChangeStateByTransaction(ReceivableCheckState state, int nodeId, DateOnly issueDate, long receivableCheckTransactionId)
        {
            if (issueDate < StateIssueDate)
                throw ReceivableCheckExceptions.InvalidTransactionIssueDateException(Number);

            State = state;
            StateNodeId = nodeId;
            StateIssueDate = issueDate;

            histories.Add(ReceivableCheckHistory.CreateForTransaction(Id, StateNodeId, State, StateIssueDate, receivableCheckTransactionId));
        }
    }

}
