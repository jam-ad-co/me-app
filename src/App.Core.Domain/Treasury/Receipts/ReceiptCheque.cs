using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptCheque : Entity<long> 
    {
        public const int NumberMaxLength = 64;
        public const int SerialMaxLength = 64;
        public const int SecondaryMaxLength = 64;
        public const int BranchTitleMaxLength = 256;
        public const int BranchCodeMaxLength = 64;
        public const int AccountNumberMaxLength = 64;
        public const int AccountOwnerMaxLength = 256;
        public const int DescriptionMaxLength = 1024;

        private ReceiptCheque()
        { 
        }

        public ReceiptCheque(long receiptId, long receivableChequeId, int cashBoxId, short operationId, short subsidiaryAccountId, 
            short bankId, string number, string serial, string secondaryNumber, string branchTitle, string branchCode, string accountNumber, 
            string accountOwner, DateOnly dueDate, decimal amount, string description)
        {
            ReceiptId = receiptId;
            ReceivableChequeId = receivableChequeId;
            CashBoxId = cashBoxId;
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            BankId = bankId;
            Number = number;
            Serial = serial;
            SecondaryNumber = secondaryNumber;
            BranchTitle = branchTitle;
            BranchCode = branchCode;
            AccountNumber = accountNumber;
            AccountOwner = accountOwner;
            DueDate = dueDate;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public long ReceivableChequeId { get; private set; }
        public int CashBoxId { get; private set; }
        public short OperationId { get; private set; }
        public short SubsidiaryAccountId { get; private set; }
        public short BankId { get; private set; }
        public string Number { get; private set; }
        public string Serial { get; private set; }
        public string SecondaryNumber { get; private set; }
        public string BranchTitle { get; private set; }
        public string BranchCode { get; private set; }
        public string AccountNumber { get; private set; }
        public string AccountOwner { get; private set; }
        public DateOnly DueDate { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(int cashBoxId, short operationId, short subsidiaryAccountId, short bankId, string number, string serial, 
            string secondaryNumber, string branchTitle, string branchCode, string accountNumber, string accountOwner, DateOnly dueDate, 
            decimal amount, string description)
        {
            CashBoxId = cashBoxId;
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            BankId = bankId;
            Number = number;
            Serial = serial;
            SecondaryNumber = secondaryNumber;
            BranchTitle = branchTitle;
            BranchCode = branchCode;
            AccountNumber = accountNumber;
            AccountOwner = accountOwner;
            DueDate = dueDate;
            Amount = amount;
            Description = description;
        }
    }
}