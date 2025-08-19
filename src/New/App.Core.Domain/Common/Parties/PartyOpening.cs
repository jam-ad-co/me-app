using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.Parties
{
    public class PartyOpening : Entity<int>
    {
        private PartyOpening()
        {
        }

        public PartyOpening(int partyId, short fiscalPeriodId, PartyBalanceStatus status, decimal balance, bool isFromClosing)
        {
            if (status == PartyBalanceStatus.Neutral)
                balance = 0;

            PartyId = partyId;
            FiscalPeriodId = fiscalPeriodId;

            Debit = 0;
            Credit = 0;

            if (status == PartyBalanceStatus.Debtor)
                Debit = balance;
            else if (status == PartyBalanceStatus.Creditor)
                Credit = balance;

            IsFromClosing = isFromClosing;
        }

        public int PartyId { get; private set; }
        public short FiscalPeriodId { get; private set; }
        public decimal Debit { get; private set; }
        public decimal Credit { get; private set; }
        public bool IsFromClosing { get; private set; }
        public decimal Balance => Debit - Credit;
        public PartyBalanceStatus BalanceStatus => Balance.GetPartyBalanceStatusFromBalance();

        public void Update(PartyBalanceStatus status, decimal balance) 
        {
            if (status == PartyBalanceStatus.Neutral)
                balance = 0;

            Debit = 0;
            Credit = 0;

            if (status == PartyBalanceStatus.Debtor)
                Debit = balance;
            else if (status == PartyBalanceStatus.Creditor)
                Credit = balance;
        }
    }
}
