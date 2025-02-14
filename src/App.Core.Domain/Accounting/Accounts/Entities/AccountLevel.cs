using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Accounting.Accounts.Entities
{
    public enum AccountLevel 
    {
        [Title("گروه")]
        Group = 1,

        [Title("کل")]
        General = 2,

        [Title("معین")]
        Subsidiary = 3
    }
}
