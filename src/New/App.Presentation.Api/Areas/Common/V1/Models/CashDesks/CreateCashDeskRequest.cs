namespace App.Presentation.Api.Areas.Common.V1.Models.CashDesks
{
    public class CreateCashDeskRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public decimal OpeningBalance { get; set; }
    }
}
