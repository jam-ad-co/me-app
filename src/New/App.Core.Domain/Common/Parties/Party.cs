using App.Core.Domain.Common.DetailAccounts;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Parties
{
    public class Party : DetailAccount
    {
        public const int NationalIdentityCodeMaxLength = 32;
        public const int EconomicCodeMaxLength = 32;

        private List<PartyOpening> openings = [];

        private Party()
        {
        }

        public Party(int id, string title, string code, short? groupId, PartyNature nature,
            string nationalIdentityCode, string economicCode, bool isActive,
            short fiscalPeriodId, PartyBalanceStatus openingBalanceStatus, decimal openingBalance)
            :base(id, code, title, DetailAccountType.Party, isActive)
        {
            GroupId = groupId;
            Nature = nature;
            NationalIdentityCode = nationalIdentityCode;
            EconomicCode = economicCode;

            openings.Add(new(Id, fiscalPeriodId, openingBalanceStatus, openingBalance, false));

            RaiseCreatedEvent();
        }

        public short? GroupId { get; private set; }
        public PartyNature Nature { get; private set; }
        public string NationalIdentityCode { get; private set; }
        public string EconomicCode { get; private set; }

        public IReadOnlyCollection<PartyOpening> Openings => openings;

        public void Update(string title, string code, short? groupId, PartyNature type,
            string nationalIdentityCode, string economicCode, bool isActive)
        {
            Update(code, title, isActive);

            GroupId = groupId;
            Nature = type;
            NationalIdentityCode = nationalIdentityCode;
            EconomicCode = economicCode;

            RaiseUpdatedEvent();
        }

        public void UpdateOpeningBalance(short fiscalPeriodId, PartyBalanceStatus status, decimal openingBalance)
        {
            var opening = openings.FirstOrDefault(x => x.FiscalPeriodId == fiscalPeriodId);

            if (opening == null)
                return;

            if (opening.IsFromClosing)
                BusinessException.Create("امکان تغییر وضعیت اول دوره وجود نداد.");

            opening.Update(status, openingBalance);

            RaiseUpdatedEvent();
        }

        public new void Delete()
        {
            base.Delete();
            RaiseDeletedEvent();
        }
    }
}
