using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.FinancialPeriods
{
    public class FinancialPeriod :  AuditableVersionedApplicationAggregateRoot<FinancialPeriod, short>
    {
        public const int TitleMaxLength = 256;

        private FinancialPeriod()
        {
        }

        public FinancialPeriod(short id, string title, DateOnly fromDate, DateOnly toDate, FinancialPeriodStatus status)
        {
            Id = id;
            Title = title;
            FromDate = fromDate;
            ToDate = toDate;
            Status = status;

            RaiseCreatedEvent();
        }

        public string Title { get; private set; }
        public DateOnly FromDate { get; private set; }
        public DateOnly ToDate { get; private set; }
        public FinancialPeriodStatus Status { get; private set; }

        public void Update(string title, DateOnly fromDate, DateOnly toDate, FinancialPeriodStatus status)
        {
            Title = title;
            FromDate = fromDate;
            ToDate = toDate;
            Status = status;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }

    public enum FinancialPeriodStatus
    {
        New = 1
    }
}
