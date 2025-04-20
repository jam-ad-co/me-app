using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.Parties
{
    public class Party : AuditableVersionedApplicationAggregateRoot<Party, int>
    {
        public const int CodeMaxLength = 32;
        public const int DisplayNameMaxLength = 256;
        public const int NationalIdentityCodeMaxLength = 32;
        public const int EconomicCodeMaxLength = 32;

        private List<PartyOpeningBalance> openingBalances = [];
        private List<PartyBalanceSnapshot> balanceSnaptshots = [];

        private Party()
        {
        }

        public Party(int id, string displayName, string code, short? groupId, PartyType type, string nationalIdentityCode, string economicCode, 
            bool isActive, int detailedAccountId, short financialPeriodId, PartyBalanceStatus openingBalanceStatus, decimal openingBalance)
        {
            Id = id;
            DisplayName = displayName;
            Code = code;
            GroupId = groupId;
            Type = type;
            NationalIdentityCode = nationalIdentityCode;
            EconomicCode = economicCode;
            IsActive = isActive;
            DetailedAccountId = detailedAccountId;

            var opening = new PartyOpeningBalance(Id, financialPeriodId, openingBalanceStatus, openingBalance, false);
            openingBalances.Add(opening);

            var snapshot = new PartyBalanceSnapshot(Id, financialPeriodId);
            balanceSnaptshots.Add(snapshot);

            RaiseCreatedEvent();
        }

        public string DisplayName { get; private set; }
        public string Code { get; private set; }
        public short? GroupId { get; private set; }
        public PartyType Type { get; private set; }
        public string NationalIdentityCode { get; private set; }
        public string EconomicCode { get; private set; }
        public bool IsActive { get; private set; }
        public int DetailedAccountId { get; private set; }

        public IReadOnlyList<PartyOpeningBalance> OpeningBalances => openingBalances;
        public IReadOnlyList<PartyBalanceSnapshot> BalanceSnaptshots => balanceSnaptshots;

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

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
