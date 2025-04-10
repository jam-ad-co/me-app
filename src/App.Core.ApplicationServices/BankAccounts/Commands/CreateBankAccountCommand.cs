using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.BankAccounts.Commands
{
    public class CreateBankAccountCommand : ICommand<long>
    {
        public CreateBankAccountCommand(string code, string title, long bankId, string branchName, string branchCode, string type, string number, string cardNumber, string iban, string ownerName, bool isActive)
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
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public long BankId { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string Type { get; set; }
        public string Number { get; set; }
        public string CardNumber { get; set; }
        public string Iban { get; set; }
        public string OwnerName { get; set; }
        public bool IsActive { get; set; }
    }
}
