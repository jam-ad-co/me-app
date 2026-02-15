namespace App.Presentation.Api.Areas.Treasury.V1.Models.PayableChecks
{
    public class ClearPayableCheckRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
    }

    public class ReturnPayableCheckRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
    }
}
