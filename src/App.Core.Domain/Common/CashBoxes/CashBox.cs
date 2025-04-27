using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.CashBoxes
{
    public class CashBox : AuditableVersionedApplicationAggregateRoot<CashBox, short>
    {
        public const int CodeMaxLength = 32;
        public const int DisplayNameMaxLength = 256;

        private List<CashBoxOpeningBalance> openingBalances = [];
        private List<CashBoxBalanceSnapshot> balanceSnaptshots = [];

        private CashBox()
        {
        }

        public CashBox(short id, string code, string title, bool isActive, int detailedAccountId, 
            short financialPeriodId, decimal openingBalance, DateOnly openingDate)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;
            DetailedAccountId = detailedAccountId;
            OpeningDate = openingDate;

            var opening = new CashBoxOpeningBalance(Id, financialPeriodId, openingBalance, openingDate, false);
            openingBalances.Add(opening);

            var snapshot = new CashBoxBalanceSnapshot(Id, financialPeriodId);
            balanceSnaptshots.Add(snapshot);

            RaiseCreatedEvent();
        }


        public string Code { get; private set; }
        public string Title { get; private set; }
        public DateOnly OpeningDate { get; private set; }
        public bool IsActive { get; private set; }
        public int DetailedAccountId { get; private set; }
        public IReadOnlyList<CashBoxOpeningBalance> OpeningBalances => openingBalances;
        public IReadOnlyList<CashBoxBalanceSnapshot> BalanceSnaptshots => balanceSnaptshots;

        public void Update(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }
}
