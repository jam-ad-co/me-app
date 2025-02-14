using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Accounting.Accounts.Entities
{
    public enum AccountNormalBalance
    {
        [Title("بدهکار")]
        Debit = 1,

        [Title("بستانکار")]
        Credit = 2
    }
}
