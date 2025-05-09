using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.CashBoxes
{
    public class CashBox : AuditableVersionedApplicationAggregateRoot<CashBox, short>
    {
        public const int CodeMaxLength = 32;
        public const int DisplayNameMaxLength = 256;

        private List<CashBoxOpening> openings = [];
        private List<CashBoxSummary> summaries = [];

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

            var opening = new CashBoxOpening(Id, financialPeriodId, openingBalance, openingDate, false);
            openings.Add(opening);

            var snapshot = new CashBoxSummary(Id, financialPeriodId);
            summaries.Add(snapshot);

            RaiseCreatedEvent();
        }


        public string Code { get; private set; }
        public string Title { get; private set; }
        public DateOnly OpeningDate { get; private set; }
        public bool IsActive { get; private set; }
        public int DetailedAccountId { get; private set; }
        public IReadOnlyList<CashBoxOpening> Openings => openings;
        public IReadOnlyList<CashBoxSummary> Summaries => summaries;

        public void Update(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }
}
