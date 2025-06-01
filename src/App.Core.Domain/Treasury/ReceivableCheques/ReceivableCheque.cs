using App.Core.Domain.Entites;
using App.Core.Domain.Exceptions;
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

        private ReceivableCheque()
        {
        }

        public ReceivableCheque(long id, int cashBoxId, int partyId, short bankId, string number, string serial, 
            string secondaryNumber, string branchTitle, string branchCode, string accountNumber, string accountOwner, 
            DateOnly dueDate, decimal amount, string description)
        {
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
            Status = ReceivableChequeStatus.New;

            RaiseCreatedEvent();
        }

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
        public ReceivableChequeStatus Status { get; private set; }

        public void Update(int cashBoxId, int partyId, short bankId, string number, string serial,
            string secondaryNumber, string branchTitle, string branchCode, string accountNumber, string accountOwner,
            DateOnly dueDate, decimal amount, string description)
        {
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
            return Status == ReceivableChequeStatus.New;
        }

        public bool CanEndorse() 
        {
            return Status == ReceivableChequeStatus.New;
        }

        public void Endorse() 
        {
            CanEndorse().IfFalse()
                .Throw(BusinessException.Create("در وضعیت جاری امکان خرج چک وجود ندارد."));

            Status = ReceivableChequeStatus.Endorsed;
        }
    }
}
