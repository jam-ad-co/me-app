using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Common.Parties
{
    public enum PartyType
    {
        [Title("حقیقی")]
        Individual = 1,

        [Title("حقوقی")]
        Legal = 2
    }
}
