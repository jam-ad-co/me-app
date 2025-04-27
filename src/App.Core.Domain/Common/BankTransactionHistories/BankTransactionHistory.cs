using App.Core.Domain.Entites;
using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.BankTransactionHistories
{
    public class BankTransactionHistory : ApplicationAggregateRoot<BankTransactionHistory, long>
    {
        public const int DescriptionMaxLength = 1024;

        private BankTransactionHistory()
        {
        }

        public BankTransactionHistory(long id, short bankId, DateOnly date, string description, decimal debit,
            decimal credit, BankTransactionType type, long referenceId, short financialPeriodId)
        {
            if (credit != 0 && debit != 0)
                throw BusinessException.Create("بدهکار و بستانکار همزمان نمی تواند مقدار داشته باشد.");

            Id = id;
            BankId = bankId;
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

        public short BankId { get; private set; }
        public DateOnly Date { get; private set; }
        public string Description { get; private set; }

        /// <summary>
        /// افزایش موجودی حساب
        /// </summary>
        public decimal Debit { get; private set; }

        /// <summary>
        /// کاهش موجودی حساب
        /// </summary>
        public decimal Credit { get; private set; }
        public BankTransactionType Type { get; private set; }
        public long ReferenceId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ModifiedAt { get; private set; }

        public void Update(short bankId, DateOnly date, string description, decimal debit, decimal credit)
        {
            if (credit != 0 && debit != 0)
                throw BusinessException.Create("بدهکار و بستانکار همزمان نمی تواند مقدار داشته باشد.");

            BankId = bankId;
            Date = date;
            Description = description;
            Debit = debit;
            Credit = credit;
            ModifiedAt = DateTime.Now;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
