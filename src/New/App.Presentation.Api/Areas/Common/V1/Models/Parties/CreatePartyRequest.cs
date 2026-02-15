using App.Core.Domain.Common.Parties;

namespace App.Presentation.Api.Areas.Common.V1.Models.Parties
{
    public class CreatePartyRequest
    {
        public string DisplayName { get; set; }
        public string Code { get; set; }
        public short? GroupId { get; set; }
        public PartyNature Type { get; set; }
        public string NationalIdentityCode { get; set; }
        public string EconomicCode { get; set; }
        public bool IsActive { get; set; }
        public PartyBalanceStatus OpeningBalanceStatus { get; set; }
        public decimal OpeningBalance { get; set; }
    }
}
