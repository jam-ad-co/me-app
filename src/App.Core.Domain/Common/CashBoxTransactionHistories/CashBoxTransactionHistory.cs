using App.Core.Domain.Entites;
using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.CashBoxTransactionHistories
{
    public class CashBoxTransactionHistory : ApplicationAggregateRoot<CashBoxTransactionHistory, long>
    {
        public const int DescriptionMaxLength = 1024;

        public CashBoxTransactionHistory()
        {
        }

        public CashBoxTransactionHistory(long id, short cashBoxId, DateOnly date, string description, decimal debit, decimal credit, 
            CashBoxTransactionHistoryType type, long referenceId, short financialPeriodId)
        {
            if (credit != 0 && debit != 0)
                throw BusinessException.Create("بدهکار و بستانکار همزمان نمی تواند مقدار داشته باشد.");

            Id = id;
            CashBoxId = cashBoxId;
            Date = date;
            Description = description;
            Debit = debit;
            Credit = credit;
            Type = type;
            ReferenceId = referenceId;
            FinancialPeriodId = financialPeriodId;
            CreatedAt = DateTime.Now;
            ModifiedAt = DateTime.Now;

            RaiseCreatedEvent();
        }

        public short CashBoxId { get; private set; }
        public DateOnly Date { get; private set; }
        public string Description { get; private set; }

        /// <summary>
        /// افزایش موجودی صندوق
        /// </summary>
        public decimal Debit { get; private set; }

        /// <summary>
        /// کاهش موجودی صندوق
        /// </summary>
        public decimal Credit { get; private set; }
        public CashBoxTransactionHistoryType Type { get; private set; }
        public long ReferenceId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ModifiedAt { get; private set; }

        public void Update(short cashBoxId, DateOnly date, string description, decimal debit, decimal credit)
        {
            if (credit != 0 && debit != 0)
                throw BusinessException.Create("بدهکار و بستانکار همزمان نمی تواند مقدار داشته باشد.");

            CashBoxId = cashBoxId;
            Date = date;
            Description = description;
            Debit = debit;
            Credit = credit;
            ModifiedAt = DateTime.Now;

            RaiseCreatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }
}
