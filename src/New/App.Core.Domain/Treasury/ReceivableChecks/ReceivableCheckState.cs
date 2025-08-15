using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Treasury.ReceivableChecks
{
    public enum ReceivableCheckState
    {
        [Title("نزد صندوق")]
        Received = 1,

        [Title("واگذار شده به بانک")]
        Deposited = 2,

        [Title("واگذار شده به غیر")]
        Endorsed = 3,

        [Title("وصول شده")]
        Cleared = 4,

        [Title("واخواست شده")]
        Dishonored = 5,

        [Title("مسترد شده")]
        Returned = 6
    }
}
