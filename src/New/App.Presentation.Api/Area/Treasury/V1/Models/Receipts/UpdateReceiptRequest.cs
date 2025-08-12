using App.Shared.Enums;

namespace App.Presentation.Api.Area.Treasury.V1.Models.Receipts
{
    public class UpdateReceiptRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public int Version { get; set; }

        public List<CashLine> CashLines { get; set; } = [];
        public List<PosLine> PosLines { get; set; } = [];
        public List<BankTransferLine> BankTransferLines { get; set; } = [];
        public List<DiscountLine> DiscountLines { get; set; } = [];

        public record CashLine(long id, int CashDeskId, decimal Amount, string Description, ChangeType ChangeType);
        public record PosLine(long id, int PosId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description, ChangeType ChangeType);
        public record BankTransferLine(long Id, int BankAccountId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description, ChangeType ChangeType);
        public record DiscountLine(long Id, decimal Amount, string Description, ChangeType ChangeType);
    }
}
