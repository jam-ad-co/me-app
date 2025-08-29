namespace App.Presentation.Api.Areas.Treasury.V1.Models.Receipts
{
    public class CreateReceiptRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public bool IsOpening { get; set; }
        public string Description { get; set; }

        public List<Cash> Cashes { get; set; } = [];
        public List<PosTransaction> PosTransactions { get; set; } = [];
        public List<BankTransfer> BankTransfers { get; set; } = [];
        public List<Discount> Discounts { get; set; } = [];
        public List<Check> Checks { get; set; } = [];

        public record Cash(int CashDeskId, decimal Amount, string Description);
        public record PosTransaction(int PosId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description);
        public record BankTransfer(int BankAccountId, DateOnly IssueDate, string ReferenceNumber, decimal Amount, string Description);
        public record Discount(decimal Amount, string Description);
        public record Check(int CashDeskId, short BankId, string Number, string SecondaryNumber, string Serial, string BranchTitle, string BranchCode,
            string AccountNumber, string AccountOwner, DateOnly DueDate, decimal Amount, string Description);
    }
}
