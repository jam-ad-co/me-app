namespace App.Presentation.Api.Area.Common.Models.CashBoxes
{
    public class CreateCashBoxRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public decimal OpeningBalance { get; set; }
        public DateOnly OpeningDate { get; set; }
    }

    public class UpdateCashBoxRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public decimal OpeningBalance { get; set; }
        public DateOnly OpeningDate { get; set; }
        public int Version { get; set; }
    }

}
