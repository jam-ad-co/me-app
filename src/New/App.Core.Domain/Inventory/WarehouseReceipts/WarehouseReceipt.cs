using App.Shared.Domain.Entites;
using App.Shared.Enums;

namespace App.Core.Domain.Inventory.WarehouseReceipts
{
    public class WarehouseReceipt : ProcessableAuditableAggregateRoot<WarehouseReceipt, long>, IHaveNumber
    {
        public const int SecondaryNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;
        public const int IssuerReferenceIdMaxLength = 64;
        public const int IssuerReferenceNumberMaxLength = 64;

        private List<WarehouseReceiptLine> lines = [];
        private List<WarehouseReceiptClaim> claims = [];

        private WarehouseReceipt()
        {
        }

        public WarehouseReceipt(long id, WarehouseReceiptType type, long number, string secondaryNumber, 
            short warehouseId, DateOnly issueDate, string description, short fiscalPeriodId,
            IssuerSystem issuerSystem, string issuerReferenceId, string issuerReferenceNumber)
        {
            Id = id;
            Type = type;
            Number = number;
            SecondaryNumber = secondaryNumber;
            WarehouseId = warehouseId;
            IssueDate = issueDate;
            Description = description;
            FiscalPeriodId = fiscalPeriodId;
            IssuerSystem = issuerSystem;
            IssuerReferenceId = issuerReferenceId;
            IssuerReferenceNumber = issuerReferenceNumber;

            RecalculateTotlaAmounts();
        }

        public WarehouseReceiptType Type { get; private set; }
        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public short WarehouseId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public decimal TotalGrossAmount { get; private set; }
        public decimal TotalDiscountAmount { get; private set; }
        public decimal TotalTaxAmount { get; private set; }
        public decimal TotalDutyAmount { get; private set; }
        public decimal TotalAdditionAmount { get; private set; }
        public decimal TotalNetAmount { get; private set; }
        public string Description { get; private set; }
        public short FiscalPeriodId { get; private set; }
        public IssuerSystem IssuerSystem { get; private set; }
        public string IssuerReferenceId { get; private set; }
        public string IssuerReferenceNumber { get; private set; }

        public ICollection<WarehouseReceiptLine> Lines => lines;
        public IReadOnlyCollection<WarehouseReceiptClaim> Claims => claims;

        public void Update(WarehouseReceiptType type, long number, string secondaryNumber,
            short warehouseId, DateOnly issueDate, string description,
            string issuerReferenceId, string issuerReferenceNumber)
        {
            Type = type;
            Number = number;
            SecondaryNumber = secondaryNumber;
            WarehouseId = warehouseId;
            IssueDate = issueDate;
            Description = description;
            IssuerReferenceId = issuerReferenceId;
            IssuerReferenceNumber = issuerReferenceNumber;

            RecalculateTotlaAmounts();
        }

        public void AddLine(int itemId, string itemCode, short unitId, decimal quantity,
            decimal baseUnitQuantity, decimal unitPrice, decimal discountAmount, decimal taxAmount, decimal dutyAmount,
            decimal additionAmount, string description)
        {
            var line = new WarehouseReceiptLine(Id, itemId, itemCode, unitId, quantity, baseUnitQuantity, unitPrice, 
                discountAmount, taxAmount, dutyAmount, additionAmount, description);

            lines.Add(line);
            RecalculateTotlaAmounts();
        }

        public void UpdateLine(long lineId, int itemId, string itemCode, short unitId, decimal quantity,
            decimal baseUnitQuantity, decimal unitPrice, decimal discountAmount, decimal taxAmount, decimal dutyAmount,
            decimal additionAmount, string description)
        {
            var line = lines.FirstOrDefault(x => x.Id == lineId);

            line.Update(itemId, itemCode, unitId, quantity, baseUnitQuantity, unitPrice,
                discountAmount, taxAmount, dutyAmount, additionAmount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteLine(long lineId)
        {
            var line = lines.FirstOrDefault(x => x.Id == lineId);

            if (line is null)
                return;

            lines.Remove(line);

            RecalculateTotlaAmounts();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }

        public void AddClaim(string key, string value)
        {
            var claim = new WarehouseReceiptClaim(Id, key, value);
            claims.Add(claim);
        }

        public void UpdateClaim(long claimId, string key, string value)
        {
            var claim = claims.FirstOrDefault(x => x.Id == claimId);

            if (claim is null)
                return;

            claim.Update(key, value);
        }

        public void DeleteClaim(long claimId)
        {
            var claim = claims.FirstOrDefault(x => x.Id == claimId);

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
            TotalGrossAmount = lines.Sum(x => x.GrossAmount);
            TotalDiscountAmount = lines.Sum(x => x.DiscountAmount);
            TotalTaxAmount = lines.Sum(x => x.TaxAmount);
            TotalDutyAmount = lines.Sum(x => x.DutyAmount);
            TotalAdditionAmount = lines.Sum(x => x.AdditionAmount);
            TotalNetAmount = lines.Sum(x => x.NetAmount);
        }
    }
}
