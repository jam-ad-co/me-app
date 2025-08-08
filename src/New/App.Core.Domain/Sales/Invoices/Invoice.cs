using App.Core.Domain.Common.Items;
using App.Framework.Domain.Entities;
using App.Framework.Validation.Throw;
using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Sales.Invoices
{
    public class Invoice : AuditableVersionedApplicationAggregateRoot<Invoice, long>, IHaveNumber
    {
        public const int DescriptionMaxLength = 1024;

        private List<InvoiceItem> items = [];

        private Invoice()
        {
        }

        public Invoice(long id, long number, int partyId, short saleTypeId, DateOnly issueDate, 
            decimal extraDiscountAmount, string description, short financialPeriodId)
        {
            Id = id;
            Number = number;
            PartyId = partyId;
            SaleTypeId = saleTypeId;
            IssueDate = issueDate;
            ExtraDiscountAmount = extraDiscountAmount;
            Description = description;
            FinancialPeriodId = financialPeriodId;

            RecalculateTotlaAmounts();
        }

        public long Number { get; private set; }
        public int PartyId { get; private set; }
        public short SaleTypeId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public decimal TotalGrossAmount { get; private set; }
        public decimal TotalItemDiscountAmount { get; private set; }
        public decimal TotalTaxAmount { get; private set; }
        public decimal TotalDutyAmount { get; private set; }
        public decimal TotalAdditionAmount { get; private set; }
        public decimal TotalItemNetAmount { get; private set; }
        public decimal ExtraDiscountAmount { get; private set; }
        public decimal PayableAmount { get; private set; }
        public string Description { get; private set; }
        public short FinancialPeriodId { get; private set; }

        public ICollection<InvoiceItem> Items => items;

        public void Update(long number, int partyId, short saleTypeId, DateOnly issueDate, decimal extraDiscountAmount, string description)
        {
            Number = number;
            PartyId = partyId;
            SaleTypeId = saleTypeId;
            IssueDate = issueDate;
            ExtraDiscountAmount = extraDiscountAmount;
            Description = description;

            RecalculateTotlaAmounts();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }

        public void AddItem(int itemId, string itemCode, string itemTitle, short warehouseId,
            short unitId, decimal quantity, decimal unitConversionRate, decimal unitPrice, decimal discountAmount,
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            var item = new InvoiceItem(Id, itemId, itemCode, itemTitle, warehouseId, unitId, quantity,
                unitConversionRate, unitPrice, discountAmount, taxAmount, dutyAmount, additionAmount, description);

            items.Add(item);
            RecalculateTotlaAmounts();
        }

        public void UpdateItem(long id, int itemId, string itemCode, string itemTitle, short warehouseId,
            short unitId, decimal quantity, decimal unitConversionRate, decimal unitPrice, decimal discountAmount,
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            var item = items.FirstOrDefault(x => x.Id == id);

            item.IfNull().Throw(BusinessException.Create($"ردیف {itemTitle} ({itemCode}) وجود ندارد."));

            item.Update(itemId, itemCode, itemTitle, warehouseId, unitId, quantity, unitConversionRate, unitPrice,
                discountAmount, taxAmount, dutyAmount, additionAmount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteItem(long id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);

            if (item is null)
                return;

            items.Remove(item);

            RecalculateTotlaAmounts();
        }

        public void FinalizeCreation()
        {
            RaiseCreatedEvent();
        }

        public void FinalizeUpdate()
        {
            RaiseUpdatedEvent();
        }

        private void RecalculateTotlaAmounts()
        {
            TotalGrossAmount = items.Sum(x => x.GrossAmount);
            TotalItemDiscountAmount = items.Sum(x => x.DiscountAmount);
            TotalTaxAmount = items.Sum(x => x.TaxAmount);
            TotalDutyAmount = items.Sum(x => x.DutyAmount);
            TotalAdditionAmount = items.Sum(x => x.AdditionAmount);
            TotalItemNetAmount = items.Sum(x => x.NetAmount);
            PayableAmount = TotalItemNetAmount - ExtraDiscountAmount;
        }
    }

    public class InvoiceItem : Entity<long> 
    {
        public const int ItemCodeMaxLength = Item.CodeMaxLength;
        public const int ItemTitleMaxLength = Item.TitleMaxLength;
        public const int DescriptionMaxLength = 1024;

        private InvoiceItem()
        {
        }

        public InvoiceItem(long invoiceId, int itemId, string itemCode, string itemTitle, short warehouseId, 
            short unitId, decimal quantity, decimal unitConversionRate, decimal unitPrice, decimal discountAmount, 
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            InvoiceId = invoiceId;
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

        public long InvoiceId { get; private set; }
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
