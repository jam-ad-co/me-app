//using App.Core.Domain.Entites;
//using App.Framework.Domain.Entities;

//namespace App.Core.Domain.Treasury.Receipts
//{
//    public class Receipt : AuditableVersionedApplicationAggregateRoot<Receipt, long>
//    {
//        public const int DescriptionMaxLength = 1024;

//        private List<ReceiptCash> cashes = [];

//        public Receipt(long id, long number, string secondaryNumber, DateOnly transactionDate, short financialPeriodId, 
//            ReceiptType type, decimal totalAmount, string description)
//        {
//            Id = id;
//            Number = number;
//            SecondaryNumber = secondaryNumber;
//            TransactionDate = transactionDate;
//            FinancialPeriodId = financialPeriodId;
//            Type = type;
//            TotalAmount = totalAmount;
//            Description = description;
//        }

//        public long Number { get; private set; }
//        public string SecondaryNumber { get; private set; }
//        public DateOnly TransactionDate { get; private set; }
//        public short FinancialPeriodId { get; private set; }
//        public ReceiptType Type { get; private set; }
//        public decimal TotalAmount { get; private set; }
//        public string Description { get; private set; }

//        public IReadOnlyList<ReceiptCash> Cashes => cashes;

//        public void AddCashItem(short PredefinedAccountMappingId, short PredefinedSubsidiaryAccountId, short PredefinedDetailedAccountId,
//            short ContextualAccountMappingId, short ContextualSubsidiaryAccountId, short ContextualDetailedAccountId,
//            decimal amount, string description)
//        {
//            var item = new ReceiptCash(Id, PredefinedAccountMappingId, PredefinedSubsidiaryAccountId, PredefinedDetailedAccountId,
//                ContextualAccountMappingId, ContextualSubsidiaryAccountId, ContextualDetailedAccountId,
//                amount, description);

//            cashes.Add(item);
//        }

//        public void FinalizeCreation() 
//        {
//            RaiseCreatedEvent();
//        }
//    }

//    public enum ReceiptType 
//    {
//        Normal = 1
//    }

//    public class ReceiptCash : Entity<long> 
//    {
//        public ReceiptCash(long receiptId, 
//            short predefinedAccountMappingId, short predefinedSubsidiaryAccountId, short predefinedDetailedAccountId, 
//            short contextualAccountMappingId, short contextualSubsidiaryAccountId, short contextualDetailedAccountId, 
//            decimal amount, string description)
//        {
//            ReceiptId = receiptId;
//            PredefinedAccountMappingId = predefinedAccountMappingId;
//            PredefinedSubsidiaryAccountId = predefinedSubsidiaryAccountId;
//            PredefinedDetailedAccountId = predefinedDetailedAccountId;
//            ContextualAccountMappingId = contextualAccountMappingId;
//            ContextualSubsidiaryAccountId = contextualSubsidiaryAccountId;
//            ContextualDetailedAccountId = contextualDetailedAccountId;
//            Amount = amount;
//            Description = description;
//        }

//        public long ReceiptId { get; private set; }
//        public short PredefinedAccountMappingId { get; private set; }
//        public short PredefinedSubsidiaryAccountId { get; private set; }
//        public short PredefinedDetailedAccountId { get; private set; }

//        public short ContextualAccountMappingId { get; private set; }
//        public short ContextualSubsidiaryAccountId { get; private set; }
//        public short ContextualDetailedAccountId { get; private set; }

//        public decimal Amount { get; private set; }
//        public string Description { get; private set; }
//    }
//}



using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.Receipts
{
    public class ReceiptBank : Entity<long> 
    {
        private ReceiptBank()
        {
        }

        public ReceiptBank(long receiptId, short operationId, short subsidiaryAccountId, int bankId, DateOnly date, 
            string referenceNumber, decimal amount, string description)
        {
            ReceiptId = receiptId;
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            BankId = bankId;
            Date = date;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }

        public long ReceiptId { get; private set; }
        public short OperationId { get; private set; }
        public short SubsidiaryAccountId { get; private set; }
        public int BankId { get; private set; }
        public DateOnly Date { get; private set; }
        public string ReferenceNumber { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public void Update(short operationId, short subsidiaryAccountId, int bankId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        {
            OperationId = operationId;
            SubsidiaryAccountId = subsidiaryAccountId;
            BankId = bankId;
            Date = date;
            ReferenceNumber = referenceNumber;
            Amount = amount;
            Description = description;
        }
    }
}