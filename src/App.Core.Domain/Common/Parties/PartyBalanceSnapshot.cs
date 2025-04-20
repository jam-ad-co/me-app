using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.Parties
{
    public class PartyBalanceSnapshot : Entity<int>
    {
        private PartyBalanceSnapshot() 
        {
        }

        public PartyBalanceSnapshot(int partyId, short financialPeriodId)
        {
            PartyId = partyId;
            FinancialPeriodId = financialPeriodId;
            TotalDebits = 0;
            TotalCredits = 0;
        }

        public int PartyId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal TotalDebits { get; private set; }
        public decimal TotalCredits { get; private set; }
        public decimal CurrentBalance => TotalDebits - TotalCredits;
        public PartyBalanceStatus CurrentBalanceStatus => CurrentBalance.GetPartyBalanceStatusFromBalance();
    }
}
