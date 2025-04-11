using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.BankAccounts.Commands
{
    public class UpdateBankAccountCommand : ICommand
    {
        public UpdateBankAccountCommand(string id, string code, string title, string bankName, string branchName, string branchCode, string type, string accountNumber, string cardNumber, string iban, string ownerName, bool isActive, int version)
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
            Version = version;
        }

        public string Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string Type { get; set; }
        public string AccountNumber { get; set; }
        public string CardNumber { get; set; }
        public string Iban { get; set; }
        public string OwnerName { get; set; }
        public bool IsActive { get; set; }
        public int Version { get; set; }
    }
}
