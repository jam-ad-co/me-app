namespace App.Presentation.Api.Area.Common.Models.BankAccounts
{
    public class UpdateBankAccountRequest
    {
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
        public decimal OpeningBalance { get; set; }
        public int Version { get; set; }
    }
}
