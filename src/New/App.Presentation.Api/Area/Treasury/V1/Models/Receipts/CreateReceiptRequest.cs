namespace App.Presentation.Api.Area.Treasury.V1.Models.Receipts
{
    public class CreateReceiptRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }

        public List<CashItem> CashItems { get; set; } = [];

        public record CashItem(int CashDeskId, decimal Amount, string Description);
    }
}
