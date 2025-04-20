namespace App.Core.Domain.Common.Parties
{
    internal static class PartyBalanceStatusExtensiosn 
    {
        public static PartyBalanceStatus GetPartyBalanceStatusFromBalance(this decimal balance) 
        {
            switch (balance)
            {
                case > 0:
                    return PartyBalanceStatus.Debtor;
                case < 0:
                    return PartyBalanceStatus.Creditor;
                default:
                    return PartyBalanceStatus.Neutral;
            }
        }
    }
}
