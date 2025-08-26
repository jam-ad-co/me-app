using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.CashDesks
{
    public class CashDesk : VersionableAuditableApplicationAggregateRoot<CashDesk, int>, IHaveCode
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;

        private List<CashDeskOpening> openings = [];

        private CashDesk()
        {
        }

        public CashDesk(int id, string code, string title, bool isActive, short fiscalPeriodId, decimal openingBalance)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;

            openings.Add(new(Id, fiscalPeriodId, openingBalance, false));

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public bool IsActive { get; private set; }

        public IReadOnlyCollection<CashDeskOpening> Openings => openings;

        public void Update(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;

            RaiseUpdatedEvent();
        }

        public void UpdateOpeningBalance(short fiscalPeriodId, decimal openingBalance)
        {
            var opening = openings.FirstOrDefault(x => x.FiscalPeriodId == fiscalPeriodId);

            if (opening == null 
                || opening.Balance == openingBalance)
                return;

            if (opening.IsFromClosing)
                BusinessException.Create("امکان تغییر وضعیت اول دوره وجود نداد.");

            opening.Update(openingBalance);

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
