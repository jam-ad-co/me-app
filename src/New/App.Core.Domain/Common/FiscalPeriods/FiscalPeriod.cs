using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.FiscalPeriods
{
    public class FiscalPeriod :  VersionableAuditableApplicationAggregateRoot<FiscalPeriod, short>
    {
        public const int TitleMaxLength = 256;

        private FiscalPeriod()
        {
        }

        public FiscalPeriod(short id, string title, DateOnly fromDate, DateOnly toDate, bool isOpening, FiscalPeriodStatus status)
        {
            Id = id;
            Title = title;
            FromDate = fromDate;
            ToDate = toDate;
            IsOpening = isOpening;
            Status = status;

            RaiseCreatedEvent();
        }

        public string Title { get; private set; }
        public DateOnly FromDate { get; private set; }
        public DateOnly ToDate { get; private set; }
        public bool IsOpening { get; private set; }
        public FiscalPeriodStatus Status { get; private set; }

        public void Update(string title, DateOnly fromDate, DateOnly toDate, FiscalPeriodStatus status)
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

    public enum FiscalPeriodStatus
    {
        New = 1
    }
}
