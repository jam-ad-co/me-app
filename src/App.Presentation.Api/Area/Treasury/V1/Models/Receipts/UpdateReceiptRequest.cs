using App.Core.Enums;

namespace App.Presentation.Api.Area.Treasury.V1.Models.Receipts
{
    public class UpdateReceiptRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public DateOnly Date { get; set; }
        public short ReasonId { get; set; }
        public int DetailedAccountId { get; set; }
        public string Description { get; set; }
        public List<CasheItem> Cashes { get; set; }
        public List<BankItem> Banks { get; set; }
        public List<PosItem> Poses { get; set; }
        public List<ChequeItem> Cheques { get; set; }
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
            public int BankAccountId { get; set; }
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

        public class ChequeItem
        {
            public long Id { get; set; }
            public short OperationId { get; set; }
            public int CashBoxId { get; set; }
            public short BankId { get; set; }
            public string Number { get; set; }
            public string Serial { get; set; }
            public string SecondaryNumber { get; set; }
            public string BranchTitle { get; set; }
            public string BranchCode { get; set; }
            public string AccountNumber { get; set; }
            public string AccountOwner { get; set; }
            public DateOnly DueDate { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }
    }
}
