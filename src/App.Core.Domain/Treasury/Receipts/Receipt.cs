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



using App.Core.Domain.Entites;

namespace App.Core.Domain.Treasury.Receipts
{
    public class Receipt : AuditableVersionedApplicationAggregateRoot<Receipt, long> 
    {
        public const int DescriptionMaxLength = 1024;
        private List<ReceiptCash> cashes = [];
        private List<ReceiptBank> banks = [];
        private List<ReceiptPos> poses = [];

        public Receipt(long id, long number, string secondaryNumber, DateOnly date, short financialPeriodId, 
            short reasonId, short subsidiaryAccountId, int detailedAccountId, string description)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            Date = date;
            FinancialPeriodId = financialPeriodId;
            TotalAmount = 0;
            ReasonId = reasonId;
            SubsidiaryAccountId = subsidiaryAccountId;
            DetailedAccountId = detailedAccountId;
            Description = description;
        }

        private Receipt()
        { 
        }

        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public DateOnly Date { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal TotalAmount { get; private set; }
        public short ReasonId { get; private set; }
        public short SubsidiaryAccountId { get; private set; }
        public int DetailedAccountId { get; private set; }
        public string Description { get; private set; }

        public IReadOnlyList<ReceiptCash> Cashes => cashes;
        public IReadOnlyList<ReceiptBank> Banks => banks;
        public IReadOnlyList<ReceiptPos> Poses => poses;

        public void Update(long number, string secondaryNumber, DateOnly date, short reasonId, 
            short subsidiaryAccountId, int detailedAccountId, string description)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            Date = date;
            ReasonId = reasonId;
            SubsidiaryAccountId = subsidiaryAccountId;
            DetailedAccountId = detailedAccountId;
            Description = description;
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }

        public void AddCashItem(short operationId, short subsidiaryAccountId, int cashBoxId, decimal amount, string description)
        {
            var cash = new ReceiptCash(Id, operationId, subsidiaryAccountId, cashBoxId, amount, description);
            cashes.Add(cash);
            TotalAmount += amount;
        }

        public void UpdateCashItem(ReceiptCash item, short operationId, short subsidiaryAccountId, int cashBoxId, decimal amount, string description)
        {
            if (item.Amount != amount)
                TotalAmount = TotalAmount - item.Amount + amount;

            item.Update(operationId, subsidiaryAccountId, cashBoxId, amount, description);
        }

        public void DeleteCashItem(ReceiptCash item)
        {
            TotalAmount -= item.Amount;
            cashes.Remove(item);
        }

        public void AddBankItem(short operationId, short subsidiaryAccountId, int bankId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        { 
            var bank = new ReceiptBank(Id, operationId, subsidiaryAccountId, bankId, date, referenceNumber, amount, description);
            banks.Add(bank);
            TotalAmount += amount;
        }

        public void UpdateBankItem(ReceiptBank item, short operationId, short subsidiaryAccountId, int bankId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        {
            if (item.Amount != amount)
                TotalAmount = TotalAmount - item.Amount + amount;

            item.Update(operationId, subsidiaryAccountId, bankId, date, referenceNumber, amount, description);
        }

        public void DeleteBankItem(ReceiptBank item) 
        {
            TotalAmount -= item.Amount;
            banks.Remove(item);
        }

        public void AddPosItem(short operationId, short subsidiaryAccountId, int posId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        {
            var bank = new ReceiptPos(Id, operationId, subsidiaryAccountId, posId, date, referenceNumber, amount, description);
            poses.Add(bank);
            TotalAmount += amount;
        }

        public void UpdatePosItem(ReceiptPos item, short operationId, short subsidiaryAccountId, int posId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        {
            if (item.Amount != amount)
                TotalAmount = TotalAmount - item.Amount + amount;

            item.Update(operationId, subsidiaryAccountId, posId, date, referenceNumber, amount, description);
        }

        public void DeletePosItem(ReceiptPos item)
        {
            TotalAmount -= item.Amount;
            poses.Remove(item);
        }

        public void FinalizeCreation()
        {
            RecalculateTotlaAmount();
            RaiseCreatedEvent();
        }

        public void FinalizeUpdate()
        {
            RecalculateTotlaAmount();
            RaiseUpdatedEvent();
        }

        private void RecalculateTotlaAmount() 
        {
            var amount = cashes.Sum(x => x.Amount);
            amount += banks.Sum(x => x.Amount);
            amount += poses.Sum(x => x.Amount);

            TotalAmount = amount;
        }
    }
}