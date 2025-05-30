using App.Core.Domain.Entites;

namespace App.Core.Domain.Treasury.Receipts
{
    public class Receipt : AuditableVersionedApplicationAggregateRoot<Receipt, long> 
    {
        public const int SecondaryNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private List<ReceiptCash> cashes = [];
        private List<ReceiptBank> banks = [];
        private List<ReceiptPos> poses = [];
        private List<ReceiptCheque> cheques = [];

        private Receipt()
        { 
        }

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
        public IReadOnlyList<ReceiptCheque> Cheques => cheques;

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

        public void AddBankItem(short operationId, short subsidiaryAccountId, int bankAccountId, DateOnly date,
            string referenceNumber, decimal amount, string description)
        { 
            var bank = new ReceiptBank(Id, operationId, subsidiaryAccountId, bankAccountId, date, referenceNumber, amount, description);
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

        public void AddChequeItem(long receivableChequeId, int cashBoxId, short operationId, short subsidiaryAccountId,
            short bankId, string number, string serial, string secondaryNumber, string branchTitle, string branchCode,
            string accountNumber, string accountOwner, DateOnly dueDate, decimal amount, string description)
        {
            var cheque = new ReceiptCheque(Id, receivableChequeId, cashBoxId, operationId, subsidiaryAccountId, bankId, number,
                serial, secondaryNumber, branchTitle, branchCode, accountNumber, accountOwner, dueDate, amount, description);

            cheques.Add(cheque);
            TotalAmount += amount;
        }

        public void UpdateChequeItem(ReceiptCheque item, int cashBoxId, short operationId, short subsidiaryAccountId,
            short bankId, string number, string serial, string secondaryNumber, string branchTitle, string branchCode,
            string accountNumber, string accountOwner, DateOnly dueDate, decimal amount, string description)
        {
            if (item.Amount != amount)
                TotalAmount = TotalAmount - item.Amount + amount;

            item.Update(cashBoxId, operationId, subsidiaryAccountId, bankId, number, serial, secondaryNumber, branchTitle, 
                branchCode, accountNumber, accountOwner, dueDate, amount, description);
        }

        public void DeleteChequeItem(ReceiptCheque item)
        {
            TotalAmount -= item.Amount;
            cheques.Remove(item);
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
            amount += cheques.Sum(x => x.Amount);

            TotalAmount = amount;
        }
    }
}