using System;
using System.Collections.Generic;

namespace App.Presentation.Api.Area.Treasury.V1.Models.Payments
{
    public class CreatePaymentRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public DateOnly Date { get; set; }
        public short ReasonId { get; set; }
        public int DetailedAccountId { get; set; }
        public string Description { get; set; }

        public List<CasheItem> CasheItems { get; set; } = [];
        public List<BankTransferItem> BankTransferItemItems { get; set; } = [];
        public List<ChequeItem> ChequeItems { get; set; } = [];
        public List<ChequeEndorsementItem> ChequeEndorsementItems { get; set; } = [];

        public class CasheItem
        {
            public short OperationId { get; set; }
            public int CashBoxId { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }

        public class BankTransferItem
        {
            public short OperationId { get; set; }
            public int BankAccountId { get; set; }
            public DateOnly Date { get; set; }
            public string ReferenceNumber { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }

        public class ChequeItem
        {
            public short OperationId { get; set; }
            public short BankAccountId { get; set; }
            public string Number { get; set; }
            public string Serial { get; set; }
            public DateOnly DueDate { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }

        public class ChequeEndorsementItem
        {
            public short OperationId { get; set; }
            public long ReceivableChequeId { get; set; }
            public string Description { get; set; }
        }
    }
} 