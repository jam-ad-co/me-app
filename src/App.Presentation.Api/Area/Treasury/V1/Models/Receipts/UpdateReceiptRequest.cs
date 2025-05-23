//using App.Core.Domain.Treasury.Receipts;

//namespace App.Presentation.Api.Area.Treasury.V1.Models.Receipts
//{
//    public class CreateReceiptRequest
//    {
//        public long Number { get; set; }
//        public string SecondaryNumber { get; set; }
//        public DateOnly TransactionDate { get; set; }
//        public short FinancialPeriodId { get; set; }
//        public ReceiptType Type { get; set; }
//        public decimal TotalAmount { get; set; }
//        public string Description { get; set; }
//        public List<CasheItem> Cashes { get; set; }

//        public class CasheItem
//        {
//            public short PredefinedAccountMappingId { get; set; }
//            public short PredefinedDetailedAccountId { get; set; }
//            public short ContextualAccountMappingId { get; set; }
//            public short ContextualDetailedAccountId { get; set; }
//            public decimal Amount { get; set; }
//            public string Description { get; set; }
//        }
//    }
//}

using App.Presentation.Api.Models;

namespace App.Presentation.Api.Area.Treasury.V1.Models.Receipts
{
    public class UpdateReceiptRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public DateOnly Date { get; set; }
        public short FinancialPeriodId { get; set; }
        public short ReasonId { get; set; }
        public int DetailedAccountId { get; set; }
        public string Description { get; set; }
        public List<CasheItem> Cashes { get; set; }
        public List<BankItem> Banks { get; set; }
        public List<PosItem> Poses { get; set; }
        public int Version { get; set; }

        public class CasheItem
        {
            public long Id { get; set; }
            public short OperationId { get; set; }
            public int CashBoxId { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class BankItem
        {
            public long Id { get; set; }
            public short OperationId { get; set; }
            public int BankId { get; set; }
            public DateOnly Date { get; set; }
            public string ReferenceNumber { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class PosItem
        {
            public long Id { get; set; }
            public short OperationId { get; set; }
            public int PosId { get; set; }
            public DateOnly Date { get; set; }
            public string ReferenceNumber { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }
    }
}
