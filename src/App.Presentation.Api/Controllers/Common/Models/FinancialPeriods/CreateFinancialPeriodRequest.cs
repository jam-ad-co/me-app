namespace App.Presentation.Api.Controllers.Common.Models.FinancialPeriods
{
    public class CreateFinancialPeriodRequest
    {
        public string Title { get; set; }
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
    }
}
