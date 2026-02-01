using App.Framework.Validation.Throw;
using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Trade.SalesProformaInvoices
{
    public class SalesProformaInvoice : ProcessableAuditableAggregateRoot<SalesProformaInvoice, long>, IHaveNumber
    {
        public const int DescriptionMaxLength = 1024;

        private List<SalesProformaInvoiceItem> items = [];
        private List<SalesProformaInvoiceCliam> claims = [];

        private SalesProformaInvoice()
        {
        }

        public SalesProformaInvoice(long id, long number, int partyId, short saleTypeId,
            DateOnly issueDate, DateOnly expireDate, string description, short fiscalPeriodId)
        {
            Id = id;
            Number = number;
            PartyId = partyId;
            SaleTypeId = saleTypeId;
            IssueDate = issueDate;
            ExpireDate = expireDate;
            Description = description;
            FiscalPeriodId = fiscalPeriodId;

            RecalculateTotlaAmounts();
        }

        public long Number { get; private set; }
        public int PartyId { get; private set; }
        public short SaleTypeId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public DateOnly ExpireDate { get; private set; }
        public decimal TotalGrossAmount { get; private set; }
        public decimal TotalDiscountAmount { get; private set; }
        public decimal TotalTaxAmount { get; private set; }
        public decimal TotalDutyAmount { get; private set; }
        public decimal TotalAdditionAmount { get; private set; }
        public decimal TotalNetAmount { get; private set; }
        public string Description { get; private set; }
        public short FiscalPeriodId { get; private set; }

        public IReadOnlyCollection<SalesProformaInvoiceItem> Items => items;
        public IReadOnlyCollection<SalesProformaInvoiceCliam> Claims => claims;

        public void Update(long number, int partyId, short saleTypeId, DateOnly issueDate, DateOnly expireDate, string description)
        {
            Number = number;
            PartyId = partyId;
            SaleTypeId = saleTypeId;
            IssueDate = issueDate;
            ExpireDate = expireDate;
            Description = description;

            RecalculateTotlaAmounts();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }

        public void AddItem(int itemId, string itemCode, string itemTitle,
            short unitId, decimal quantity, decimal unitConversionRate, decimal unitPrice, decimal discountAmount,
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            var item = new SalesProformaInvoiceItem(Id, itemId, itemCode, itemTitle, unitId, quantity,
                unitConversionRate, unitPrice, discountAmount, taxAmount, dutyAmount, additionAmount, description);

            items.Add(item);
            RecalculateTotlaAmounts();
        }

        public void UpdateItem(long id, int itemId, string itemCode, string itemTitle,
            short unitId, decimal quantity, decimal unitConversionRate, decimal unitPrice, decimal discountAmount,
            decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
        {
            var item = items.FirstOrDefault(x => x.Id == id);

            item.IfNull().Throw(BusinessException.Create($"ردیف {itemTitle} ({itemCode}) وجود ندارد."));

            item.Update(itemId, itemCode, itemTitle, unitId, quantity, unitConversionRate, unitPrice,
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

        public void AddClaim(string key, string value)
        {
            var claim = new SalesProformaInvoiceCliam(Id, key, value);
            claims.Add(claim);
        }

        public void UpdateClaim(long id, string key, string value)
        {
            var claim = claims.FirstOrDefault(x => x.Id == id);

            if (claim is null)
                return;

            claim.Update(key, value);
        }

        public void DeleteClaim(long id)
        {
            var claim = claims.FirstOrDefault(x => x.Id == id);

            if (claim is null)
                return;

            claims.Remove(claim);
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
            TotalDiscountAmount = items.Sum(x => x.DiscountAmount);
            TotalTaxAmount = items.Sum(x => x.TaxAmount);
            TotalDutyAmount = items.Sum(x => x.DutyAmount);
            TotalAdditionAmount = items.Sum(x => x.AdditionAmount);
            TotalNetAmount = items.Sum(x => x.NetAmount);
        }
    }
}
