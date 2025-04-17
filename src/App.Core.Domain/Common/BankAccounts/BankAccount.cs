using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.BankAccounts
{
    public class BankAccount : AuditableVersionedApplicationAggregateRoot<BankAccount, short>
    {
        public const int CodeMaxLength = 64;
        public const int TitleMaxLength = 256;
        public const int BankNameMaxLength = 256;
        public const int BranchNameMaxLength = 256;
        public const int BranchCodeMaxLength = 64;
        public const int TypeMaxLength = 64;
        public const int AccountNumberMaxLength = 64;
        public const int CardNumberMaxLength = 64;
        public const int IbanMaxLength = 64;
        public const int OwnerNameMaxLength = 256;

        private BankAccount() 
        {
        }

        public BankAccount(short id, string code, string title, string bankName, string branchName,
            string branchCode, string type, string accountNumber, string cardNumber, string iban,
            string ownerName, bool isActive, decimal openingBalance, int detailedAccountId)
        {
            Id = id;
            Code = code;
            Title = title;
            BankName = bankName;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            AccountNumber = accountNumber;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;
            OpeningBalance = openingBalance;
            DetailedAccountId = detailedAccountId;

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public string BankName { get; private set; }
        public string BranchName { get; private set; }
        public string BranchCode { get; private set; }
        public string Type { get; private set; }
        public string AccountNumber { get; private set; }
        public string CardNumber { get; private set; }
        public string Iban { get; private set; }
        public string OwnerName { get; private set; }
        public bool IsActive { get; private set; }
        public decimal OpeningBalance { get; private set; }
        public decimal Balance { get; private set; }
        public int DetailedAccountId { get; set; }

        public void Update(string code, string title, string bankName, string branchName,
            string branchCode, string type, string accountNumber, string cardNumber,
            string iban, string ownerName, bool isActive, decimal openingBalance)
        {
            Code = code;
            Title = title;
            BankName = bankName;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            AccountNumber = accountNumber;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;
            OpeningBalance = openingBalance;
            Balance = 100;
            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
