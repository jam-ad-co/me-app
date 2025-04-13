namespace App.Presentation.Api.Area.Common.Models.FinancialPeriods
{
    public class CreateFinancialPeriodRequest
    {
        public string Title { get; set; }
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
    }
}
