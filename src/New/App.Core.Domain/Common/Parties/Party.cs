using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.Parties
{
    public class Party : VersionableAuditableApplicationAggregateRoot<Party, int>, IHaveCode
    {
        public const int CodeMaxLength = 32;
        public const int DisplayNameMaxLength = 256;
        public const int NationalIdentityCodeMaxLength = 32;
        public const int EconomicCodeMaxLength = 32;

        private List<PartyOpening> openings = [];

        private Party()
        {
        }

        public Party(int id, string displayName, string code, short? groupId, PartyType type,
            string nationalIdentityCode, string economicCode, bool isActive,
            short fiscalPeriodId, PartyBalanceStatus openingBalanceStatus, decimal openingBalance)
        {
            Id = id;
            DisplayName = displayName;
            Code = code;
            GroupId = groupId;
            Type = type;
            NationalIdentityCode = nationalIdentityCode;
            EconomicCode = economicCode;
            IsActive = isActive;

            openings.Add(new(Id, fiscalPeriodId, openingBalanceStatus, openingBalance, false));

            RaiseCreatedEvent();
        }

        public string DisplayName { get; private set; }
        public string Code { get; private set; }
        public short? GroupId { get; private set; }
        public PartyType Type { get; private set; }
        public string NationalIdentityCode { get; private set; }
        public string EconomicCode { get; private set; }
        public bool IsActive { get; private set; }

        public IReadOnlyCollection<PartyOpening> Openings => openings;

        public void Update(string displayName, string code, short? groupId, PartyType type,
            string nationalIdentityCode, string economicCode, bool isActive)
        {
            DisplayName = displayName;
            Code = code;
            GroupId = groupId;
            Type = type;
            NationalIdentityCode = nationalIdentityCode;
            EconomicCode = economicCode;
            IsActive = isActive;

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

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
