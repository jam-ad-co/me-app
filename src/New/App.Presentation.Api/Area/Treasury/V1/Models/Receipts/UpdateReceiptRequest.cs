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

        public List<Cash> Cashes { get; set; } = [];
        public List<PosTransaction> PosTransactions { get; set; } = [];
        public List<BankTransfer> BankTransfers { get; set; } = [];
        public List<Discount> Discounts { get; set; } = [];
        public List<Check> Checks { get; set; } = [];

        public record Cash(long id, int CashDeskId, decimal Amount, string Description, ChangeType ChangeType);
        public record PosTransaction(long id, int PosId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description, ChangeType ChangeType);
        public record BankTransfer(long Id, int BankAccountId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description, ChangeType ChangeType);
        public record Discount(long Id, decimal Amount, string Description, ChangeType ChangeType);
        public record Check(long Id, int CashDeskId, short BankId, string Number, string SecondaryNumber, string Serial, string BranchTitle, string BranchCode,
            string AccountNumber, string AccountOwner, DateOnly DueDate, decimal Amount, string Description, ChangeType ChangeType);
    }
}
