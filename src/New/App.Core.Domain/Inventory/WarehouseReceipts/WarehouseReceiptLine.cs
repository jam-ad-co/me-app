using App.Core.Domain.Common.Items;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Inventory.WarehouseReceipts
{
    public class WarehouseReceiptLine : Entity<long> 
    {
        public const int ItemCodeMaxLength = Item.CodeMaxLength;
        public const int DescriptionMaxLength = 1024;

        private WarehouseReceiptLine()
        {
        }

        public WarehouseReceiptLine(long warehouseReceiptId, int itemId, string itemCode, short unitId, decimal quantity,
            decimal baseUnitQuantity, decimal unitPrice, decimal discountAmount, decimal taxAmount, decimal dutyAmount,
            decimal additionAmount, string description)
        {
            WarehouseReceiptId = warehouseReceiptId;
            ItemId = itemId;
            ItemCode = itemCode;
            UnitId = unitId;
            Quantity = quantity;
            BaseUnitQuantity = baseUnitQuantity;
            UnitPrice = unitPrice;
            DiscountAmount = discountAmount;
            TaxAmount = taxAmount;
            DutyAmount = dutyAmount;
            AdditionAmount = additionAmount;
            Description = description;

            GrossAmount = quantity * unitPrice;
            NetAmount = GrossAmount - DiscountAmount + TaxAmount + DutyAmount + AdditionAmount;
        }

        public long WarehouseReceiptId { get; private set; }
        public int ItemId { get; private set; }
        public string ItemCode { get; private set; }
        public short UnitId { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal BaseUnitQuantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal GrossAmount { get; private set; }
        public decimal DiscountAmount { get; private set; }
        public decimal TaxAmount { get; private set; }
        public decimal DutyAmount { get; private set; }
        public decimal AdditionAmount { get; private set; }
        public decimal NetAmount { get; private set; }
        public string Description { get; private set; }

        public void Update(int itemId, string itemCode, short unitId, decimal quantity,
            decimal baseUnitQuantity, decimal unitPrice, decimal discountAmount, decimal taxAmount, decimal dutyAmount,
            decimal additionAmount, string description)
        {
            ItemId = itemId;
            ItemCode = itemCode;
            UnitId = unitId;
            Quantity = quantity;
            BaseUnitQuantity = baseUnitQuantity;
            UnitPrice = unitPrice;
            DiscountAmount = discountAmount;
            TaxAmount = taxAmount;
            DutyAmount = dutyAmount;
            AdditionAmount = additionAmount;
            Description = description;

            GrossAmount = quantity * unitPrice;
            NetAmount = GrossAmount - DiscountAmount + TaxAmount + DutyAmount + AdditionAmount;
        }
    }
}
