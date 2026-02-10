using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Inventory.WarehouseReceipts
{
    public enum WarehouseReceiptType 
    {
        [Title("سایر")]
        Other = 0,

        [Title("موجودی ابتدای دوره")]
        Opening = 1,

        [Title("خرید")]
        Purchase = 2,

        [Title("برگشت از فروش")]
        SalesReturn = 3,

        [Title("انتقال از انبار دیگر")]
        TransferIn = 4,

        [Title("مازاد انبارگردانی")]
        Overage = 5,

        [Title("تولید")]
        Production = 6,

        [Title("اصلاح موجودی")]
        Correction = 8
    }
}
