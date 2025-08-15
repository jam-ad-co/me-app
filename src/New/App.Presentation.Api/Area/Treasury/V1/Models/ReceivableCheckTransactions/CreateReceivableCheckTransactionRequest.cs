using App.Core.Domain.Treasury.ReceivableCheckBankings;

namespace App.Presentation.Api.Area.Treasury.V1.Models.ReceivableCheckTransactions
{
    public class CreateReceivableCheckTransactionRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public long ReceivableCheckId { get; set; }
        public ReceivableCheckTransactionType Type { get; private set; }
        public int DebtorNodeId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
    }
}
