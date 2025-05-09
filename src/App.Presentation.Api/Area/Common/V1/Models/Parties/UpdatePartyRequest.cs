using App.Core.Domain.Common.Parties;

namespace App.Presentation.Api.Area.Common.V1.Models.Parties
{
    public class UpdatePartyRequest
    {
        public string DisplayName { get; set; }
        public string Code { get; set; }
        public short? GroupId { get; set; }
        public PartyType Type { get; set; }
        public string NationalIdentityCode { get; set; }
        public string EconomicCode { get; set; }
        public bool IsActive { get; set; }
        public int Version { get; set; }
    }
}
