namespace App.Presentation.Api.Area.Treasury.V1.Models.Receipts
{
    public class CreateReceiptRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }

        public List<CashLine> CashLines { get; set; } = [];
        public List<PosLine> PosLines { get; set; } = [];
        public List<BankTransferLine> BankTransferLines { get; set; } = [];
        public List<DiscountLine> DiscountLines { get; set; } = [];

        public record CashLine(int CashDeskId, decimal Amount, string Description);
        public record PosLine(int PosId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description);
        public record BankTransferLine(int BankAccountId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description);
        public record DiscountLine(decimal Amount, string Description);
    }
}
