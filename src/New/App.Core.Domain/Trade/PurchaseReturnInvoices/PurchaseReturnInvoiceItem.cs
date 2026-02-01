using App.Core.Domain.Common.Items;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Trade.PurchaseReturnInvoices
{
    public class PurchaseReturnInvoiceItem : Entity<long>
    {
        public const int ItemCodeMaxLength = Item.CodeMaxLength;
        public const int ItemTitleMaxLength = Item.TitleMaxLength;
        public const int DescriptionMaxLength = 1024;

        private PurchaseReturnInvoiceItem()
        {
        }

        public PurchaseReturnInvoiceItem(long purchaseReturnInvoiceId, int itemId, string itemCode, string itemTitle, short warehouseId,
            short unitId, decimal quantity, decimal unitConversionRate, decimal unitPrice, decimal discountAmount,
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            PurchaseReturnInvoiceId = purchaseReturnInvoiceId;
            ItemId = itemId;
            ItemCode = itemCode;
            ItemTitle = itemTitle;
            WarehouseId = warehouseId;
            UnitId = unitId;
            Quantity = quantity;
            BaseUnitQuantity = quantity * unitConversionRate;
            UnitPrice = unitPrice;
            DiscountAmount = discountAmount;
            TaxAmount = taxAmount;
            DutyAmount = dutyAmount;
            AdditionAmount = additionAmount;
            Description = description;

            GrossAmount = quantity * unitPrice;
            NetAmount = GrossAmount - DiscountAmount + TaxAmount + DutyAmount + AdditionAmount;
        }

        public long PurchaseReturnInvoiceId { get; private set; }
        public int ItemId { get; private set; }
        public string ItemCode { get; private set; }
        public string ItemTitle { get; private set; }
        public short WarehouseId { get; private set; }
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

        public void Update(int itemId, string itemCode, string itemTitle, short warehouseId,
            short unitId, decimal quantity, decimal baseUnitConversionRate, decimal unitPrice, decimal discountAmount,
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            ItemId = itemId;
            ItemCode = itemCode;
            ItemTitle = itemTitle;
            WarehouseId = warehouseId;
            UnitId = unitId;
            Quantity = quantity;
            BaseUnitQuantity = quantity * baseUnitConversionRate;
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
