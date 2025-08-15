using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Treasury.ReceivableCheckBankings
{
    public enum ReceivableCheckTransactionType
    {
        [Title("واگذار به بانک")]
        Deposit = 1,

        [Title("وصول")]
        Clear = 2,

        [Title("واخواست")]
        Dishonor = 3,

        [Title("واگذار به غیر")]
        Endorse = 4,

        [Title("استرداد")]
        Return = 5,

        [Title("استرداد از واگذاری به غیر")]
        ReturnEndorsement = 6
    }
}
