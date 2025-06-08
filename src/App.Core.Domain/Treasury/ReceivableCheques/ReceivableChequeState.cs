using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Treasury.ReceivableCheques
{
    public enum ReceivableChequeState 
    {
        [Title("نزد صندوق")]
        Received = 1,

        [Title("واگذار شده به بانک")]
        Deposited = 2,

        [Title("خرج شده")]
        Endorsed = 3,

        [Title("وصول شده")]
        Collected = 4,

        [Title("واخواست شده")]
        Protested = 5,

        [Title("مسترد شده")]
        Returned = 6
    }
}
