namespace App.Presentation.Api.Area.Common.V1.Models.BankAccounts
{
    public class UpdateBankAccountOpeningBalanceRequest 
    {
        public decimal OpeningBalance { get; set; }
        public int Version { get; set; }
    }
}
