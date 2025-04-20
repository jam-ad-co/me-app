using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Common.Parties
{
    /// <summary>
    /// مثبت = طلب ما و منفی = بدهی ماه
    /// مثبت یعنی طرف حساب بدهکاراست و من طلبکار
    /// منفی یعنی طرف حساب طلبکار است و من بدهکار
    /// </summary>
    public enum PartyBalanceStatus 
    {
        [Title("بی حساب")]
        Neutral = 0,

        [Title("بدهکار")]
        Debtor = 1,

        [Title("بستانکار")]
        Creditor = -1,
    }
}
