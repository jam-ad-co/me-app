using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.Items
{
    public class ItemOpening : Entity<long> 
    {
        private ItemOpening()
        {
        }

        public ItemOpening(int itemId, short fiscalPeriodId, short warehouseId, decimal quantity, decimal purchasePrice, bool isFromClosing)
        {
            ItemId = itemId;
            FiscalPeriodId = fiscalPeriodId;
            WarehouseId = warehouseId;
            Quantity = quantity;
            PurchasePrice = purchasePrice;
            IsFromClosing = isFromClosing;
        }

        public int ItemId { get; private set; }
        public short FiscalPeriodId { get; private set; }
        public short WarehouseId { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal PurchasePrice { get; private set; }
        public bool IsFromClosing { get; private set; }

        public void Update(decimal quantity, decimal purchasePrice) 
        {
            Quantity = quantity;
            PurchasePrice = purchasePrice;
        }
    }
}
