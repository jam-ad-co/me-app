using App.Shared.Domain.Entites;
using App.Shared.Domain.Events;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.BankAccounts
{
    public class BankAccount : VersionableAuditableApplicationAggregateRoot<BankAccount, int>
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;
        public const int BranchNameMaxLength = 64;
        public const int BranchCodeMaxLength = 64;
        public const int TypeMaxLength = 64;
        public const int AccountNumberMaxLength = 64;
        public const int CardNumberMaxLength = 64;
        public const int IbanMaxLength = 64;
        public const int OwnerNameMaxLength = 256;

        private List<BankAccountOpening> openings = [];

        private BankAccount()
        {
        }

        public BankAccount(int id, string code, string title, short bankId, string branchName, string branchCode, 
            string type, string accountNumber, string cardNumber, string iban, string ownerName, bool isActive,
            short fiscalPeriodId, decimal openingBalance)
        {
            Id = id;
            Code = code;
            Title = title;
            BankId = bankId;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            AccountNumber = accountNumber;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;

            openings.Add(new(Id, fiscalPeriodId, openingBalance, false));

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public short BankId { get; private set; }
        public string BranchName { get; private set; }
        public string BranchCode { get; private set; }
        public string Type { get; private set; }
        public string AccountNumber { get; private set; }
        public string CardNumber { get; private set; }
        public string Iban { get; private set; }
        public string OwnerName { get; private set; }
        public bool IsActive { get; private set; }

        public IReadOnlyCollection<BankAccountOpening> Openings => openings;

        public void Update(string code, string title, short bankId, string branchName, string branchCode,
            string type, string accountNumber, string cardNumber, string iban, string ownerName, bool isActive)
        {
            Code = code;
            Title = title;
            BankId = bankId;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            AccountNumber = accountNumber;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;

            RaiseUpdatedEvent();
        }

        public void UpdateOpeningBalance(short fiscalPeriodId, decimal openingBalance) 
        {
            var opening = openings.FirstOrDefault(x => x.FiscalPeriodId == fiscalPeriodId);

            if (opening == null)
                return;

            if(opening.Balance == openingBalance) 
                return;

            if (opening.IsFromClosing)
                BusinessException.Create("امکان تغییر وضعیت اول دوره وجود نداد.");

            opening.Update(openingBalance);

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }
}
