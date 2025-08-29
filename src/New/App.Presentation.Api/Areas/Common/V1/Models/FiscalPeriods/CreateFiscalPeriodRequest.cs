namespace App.Presentation.Api.Areas.Common.V1.Models.FiscalPeriods
{
    public class CreateFiscalPeriodRequest
    {
        public string Title { get; set; }
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
    }
}
