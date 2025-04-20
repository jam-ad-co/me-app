using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.Parties
{
    public class PartyOpeningBalance : Entity<int>
    {
        private PartyOpeningBalance() 
        {
        }

        public PartyOpeningBalance(int partyId, short financialPeriodId, decimal debit, decimal credit, bool isFeedFromClosingOperation)
        {
            PartyId = partyId;
            FinancialPeriodId = financialPeriodId;
            Debit = debit;
            Credit = credit;
            IsFeedFromClosingOperation = isFeedFromClosingOperation;
        }

        public PartyOpeningBalance(int partyId, short financialPeriodId, PartyBalanceStatus status, decimal balance, bool isFeedFromClosingOperation)
        {
            PartyId = partyId;
            FinancialPeriodId = financialPeriodId;

            Debit = 0;
            Credit = 0;

            if (status == PartyBalanceStatus.Debtor)
                Debit = balance;
            else if (status == PartyBalanceStatus.Creditor)
                Credit = balance;

            IsFeedFromClosingOperation = isFeedFromClosingOperation;
        }

        public int PartyId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal Debit { get; private set; }
        public decimal Credit { get; private set; }
        public bool IsFeedFromClosingOperation { get; private set; }
        public decimal OpeningBalance => Debit - Credit;
        public PartyBalanceStatus OpeningBalanceStatus => OpeningBalance.GetPartyBalanceStatusFromBalance();
    }
}
