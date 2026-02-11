using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Inventory.WarehouseIssues
{
    public enum WarehouseIssueType
    {
        [Title("سایر")]
        Other = 0,

        [Title("فروش")]
        Sales = 1,

        [Title("برگشت از خرید")]
        PurchaseReturn = 2,

        [Title("انتقال به انبار دیگر")]
        TransferOut = 2,

        [Title("کسری انبارگردانی")]
        Shortage = 4,

        [Title("مصرف داخلی")]
        Consumption = 5,

        [Title("ضایعات و خرابی")]
        Scrap = 6,

        [Title("مصرف در تولید")]
        Production = 7,

        [Title("اصلاح موجودی")]
        Correction = 8
    }
}
