using App.Core.Domain.Entites;

namespace App.Core.Domain.BankAccounts.Entities
{
    public class BankAccount : BaseAggregateRoot<BankAccount>
    {
        private BankAccount()
        {
        }

        public BankAccount(long id, string code, string title, long bankId, string branchName, string branchCode, string type, string number, string cardNumber, string iban, string ownerName, bool isActive)
        {
            Id = id;
            Code = code;
            Title = title;
            BankId = bankId;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            Number = number;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;

            Created();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public long BankId { get; private set; }
        public string BranchName { get; private set; }
        public string BranchCode { get; private set; }
        public string Type { get; private set; }
        public string Number { get; private set; }
        public string CardNumber { get; private set; }
        public string Iban { get; private set; }
        public string OwnerName { get; private set; }
        public bool IsActive { get; private set; }

        public void Update(string code, string title, long bankId, string branchName, string branchCode, string type, string number, string cardNumber, string iban, string ownerName, bool isActive)
        {
            Code = code;
            Title = title;
            BankId = bankId;
            BranchName = branchName;
            BranchCode = branchCode;
            Type = type;
            Number = number;
            CardNumber = cardNumber;
            Iban = iban;
            OwnerName = ownerName;
            IsActive = isActive;

            Updated();
        }

        public void Delete() 
        {
            Deleted();
        }
    }
}
