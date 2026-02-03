using App.Shared.Enums;

namespace App.Presentation.Api.Areas.Expenses.V1.Models.ExpenseInvoices
{
    public class UpdateExpenseInvoiceRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public List<Line> Lines { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];
        public int? Version { get; set; }

        public class Line
        {
            public long Id { get; set; }
            public int ExpenseId { get; set; }
            public string Title { get; set; }
            public decimal GrossAmount { get; set; }
            public decimal DiscountAmount { get; set; }
            public decimal TaxAmount { get; set; }
            public decimal DutyAmount { get; set; }
            public decimal AdditionAmount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class Claim
        {
            public long Id { get; set; }
            public string Key { get; set; }
            public string Value { get; set; }
            public ChangeType ChangeType { get; set; }
        }
    }
}
