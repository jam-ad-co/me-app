using App.Core.Domain.Common.Parties;

namespace App.Presentation.Api.Area.Common.V1.Models.Parties
{
    public class UpdatePartyOpeningBalanceRequest 
    {
        public PartyBalanceStatus OpeningBalanceStatus { get; set; }
        public decimal OpeningBalance { get; set; }
        public int Version { get; set; }
    }
}
