using App.Core.Domain.Treasury.Receipts;

namespace App.Presentation.Api.Area.Treasury.V1.Models.Receipts
{
    public class CreateReceiptRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public DateOnly TransactionDate { get; set; }
        public short FinancialPeriodId { get; set; }
        public ReceiptType Type { get; set; }
        public decimal TotalAmount { get; set; }
        public string Description { get; set; }
        public List<CasheItem> Cashes { get; set; }

        public class CasheItem
        {
            public short PredefinedAccountMappingId { get; set; }
            public short PredefinedDetailedAccountId { get; set; }
            public short ContextualAccountMappingId { get; set; }
            public short ContextualDetailedAccountId { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }
    }
}
