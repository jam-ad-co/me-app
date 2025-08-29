using App.Core.Domain.Common.Parties;

namespace App.Presentation.Api.Areas.Common.V1.Models.Parties
{
    public class UpdatePartyOpeningBalanceRequest 
    {
        public PartyBalanceStatus OpeningBalanceStatus { get; set; }
        public decimal OpeningBalance { get; set; }
    }
}
