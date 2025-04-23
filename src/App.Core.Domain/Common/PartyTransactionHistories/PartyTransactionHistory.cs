using App.Core.Domain.Entites;
using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.PartyTransactionHistories
{
    public class PartyTransactionHistory : ApplicationAggregateRoot<PartyTransactionHistory, long>
    {
        public const int DescriptionMaxLength = 1024;

        private PartyTransactionHistory()
        {
        }

        public PartyTransactionHistory(long id, int partyId, DateOnly date, string description, decimal debit,
            decimal credit, PartyTransactionHistoryType type, long referenceId, short financialPeriodId)
        {
            if (credit != 0 && debit != 0)
                throw BusinessException.Create("بدهکار و بستانکار همزمان نمی تواند مقدار داشته باشد.");

            Id = id;
            PartyId = partyId;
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

        public int PartyId { get; private set; }
        public DateOnly Date { get; private set; }
        public string Description { get; private set; }
        public decimal Debit { get; private set; }
        public decimal Credit { get; private set; }
        public PartyTransactionHistoryType Type { get; private set; }
        public long ReferenceId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ModifiedAt { get; private set; }

        public void Update(short partyId, DateOnly date, string description, decimal debit, decimal credit)
        {
            if (credit != 0 && debit != 0)
                throw BusinessException.Create("بدهکار و بستانکار همزمان نمی تواند مقدار داشته باشد.");

            PartyId = partyId;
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
