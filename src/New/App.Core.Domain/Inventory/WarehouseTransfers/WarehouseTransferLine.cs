using App.Core.Domain.Common.Items;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Inventory.WarehouseTransfers
{
    public class WarehouseTransferLine : Entity<long>
    {
        public const int ItemCodeMaxLength = Item.CodeMaxLength;
        public const int DescriptionMaxLength = 1024;

        private WarehouseTransferLine()
        {
        }

        public WarehouseTransferLine(long warehouseTransferId, int itemId, string itemCode,
            short unitId, decimal quantity, decimal baseUnitQuantity, string description)
        {
            WarehouseTransferId = warehouseTransferId;
            ItemId = itemId;
            ItemCode = itemCode;
            UnitId = unitId;
            Quantity = quantity;
            BaseUnitQuantity = baseUnitQuantity;
            Description = description;
        }

        public long WarehouseTransferId { get; private set; }
        public int ItemId { get; private set; }
        public string ItemCode { get; private set; }
        public short UnitId { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal BaseUnitQuantity { get; private set; }
        public string Description { get; private set; }

        public void Update(int itemId, string itemCode,
            short unitId, decimal quantity, decimal baseUnitQuantity, string description)
        {
            ItemId = itemId;
            ItemCode = itemCode;
            UnitId = unitId;
            Quantity = quantity;
            BaseUnitQuantity = baseUnitQuantity;
            Description = description;
        }
    }
}
