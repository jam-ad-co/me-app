namespace App.Presentation.Api.Areas.Treasury.V1.Models.Payments
{
    public class CreatePaymentRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int DetailAccountId { get; set; }
        public DateOnly IssueDate { get; set; }
        public int Type { get; set; }
        public string Description { get; set; }
        public List<Check> Checks { get; set; } = [];

        public class Check
        {
            public string Number { get; set; }
            public string SecondaryNumber { get; set; }
            public string Serial { get; set; }
            public short BankAccountId { get; set; }
            public decimal Amount { get; set; }
            public DateOnly DueDate { get; set; }
            public string Description { get; set; }
        }
    }
}
