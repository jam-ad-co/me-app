using App.Core.Domain.Common.DetailAccounts;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.CashDesks
{
    public class CashDesk : DetailAccount
    {
        private List<CashDeskOpening> openings = [];

        private CashDesk()
        {
        }

        public CashDesk(int id, string code, string title, bool isActive, short fiscalPeriodId, decimal openingBalance)
            :base(id, code, title, DetailAccountType.CashDesk, isActive)
        {
            openings.Add(new(Id, fiscalPeriodId, openingBalance, false));

            RaiseCreatedEvent();
        }

        public IReadOnlyCollection<CashDeskOpening> Openings => openings;

        public new void Update(string code, string title, bool isActive)
        {
            base.Update(code, title, isActive);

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

        public new void Delete()
        {
            base.Delete();
            RaiseDeletedEvent();
        }
    }
}
