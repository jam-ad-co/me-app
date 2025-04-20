using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.BankAccountTransactionHistories
{
    public class BankAccountTransactionHistory : ApplicationAggregateRoot<BankAccountTransactionHistory, long>
    {
        public const int DescriptionMaxLength = 1024;

        private BankAccountTransactionHistory() 
        {
        }

        public BankAccountTransactionHistory(long id, short bankAccountId, DateOnly date, string description, decimal increaseAmount, 
            decimal decreaseAmount, BankAccountTransactionHistoryType type, long referenceId, short financialPeriodId)
        {
            Id = id;
            BankAccountId = bankAccountId;
            Date = date;
            Description = description;
            IncreaseAmount = increaseAmount;
            DecreaseAmount = decreaseAmount;
            Type = type;
            ReferenceId = referenceId;
            FinancialPeriodId = financialPeriodId;
            CreatedAt = DateTime.Now;
            ModifiedAt = DateTime.Now;

            RaiseCreatedEvent();
        }

        public short BankAccountId { get; private set; }
        public DateOnly Date { get; private set; }
        public string Description { get; private set; }
        public decimal IncreaseAmount { get; private set; }
        public decimal DecreaseAmount { get; private set; }
        public BankAccountTransactionHistoryType Type { get; private set; }
        public long ReferenceId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ModifiedAt { get; private set; }

        public void Update(short bankAccountId, DateOnly date, string description, decimal increaseAmount, decimal decreaseAmount)
        {
            BankAccountId = bankAccountId;
            Date = date;
            Description = description;
            IncreaseAmount = increaseAmount;
            DecreaseAmount = decreaseAmount;
            ModifiedAt = DateTime.Now;

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }
}
