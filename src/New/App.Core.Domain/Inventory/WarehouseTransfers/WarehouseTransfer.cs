using App.Framework.Extensions.Enums;
using App.Shared.Domain.Entites;
using System.ComponentModel;

namespace App.Core.Domain.Inventory.WarehouseTransfers
{
    [Name("Warehouse Transfer")]
    [Title("انتقال بین انبار")]
    [Description("جابجایی کالا بین دو انبار")]
    public class WarehouseTransfer : ProcessableAuditableAggregateRoot<WarehouseTransfer, long>, IHaveNumber
    {
        public const int DescriptionMaxLength = 1024;

        private List<WarehouseTransferLine> lines = [];
        private List<WarehouseTransferClaim> claims = [];

        private WarehouseTransfer()
        {
        }

        public WarehouseTransfer(long id, long number, short fromWarehouseId, short toWarehouseId, 
            DateOnly issueDate, string description, short fiscalPeriodId)
        {
            Id = id;
            Number = number;
            FromWarehouseId = fromWarehouseId;
            ToWarehouseId = toWarehouseId;
            IssueDate = issueDate;
            Description = description;
            FiscalPeriodId = fiscalPeriodId;
        }

        public long Number { get; private set; }
        public short FromWarehouseId { get; private set; }
        public short ToWarehouseId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public string Description { get; private set; }
        public short FiscalPeriodId { get; private set; }
        public long? WarehouseIssueId { get; private set; }
        public long? WarehouseReceiptId { get; private set; }

        public ICollection<WarehouseTransferLine> Lines => lines;
        public IReadOnlyCollection<WarehouseTransferClaim> Claims => claims;

        public void Update(long number, short fromWarehouseId, short toWarehouseId,
            DateOnly issueDate, string description, short fiscalPeriodId)
        {
            Number = number;
            FromWarehouseId = fromWarehouseId;
            ToWarehouseId = toWarehouseId;
            IssueDate = issueDate;
            Description = description;
            FiscalPeriodId = fiscalPeriodId;
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }

        public void AddLine(int itemId, string itemCode, short unitId, 
            decimal quantity, decimal baseUnitQuantity, string description)
        {
            var line = new WarehouseTransferLine(Id, itemId, itemCode, unitId, quantity, baseUnitQuantity, description);

            lines.Add(line);
        }

        public void UpdateLine(long lineId, int itemId, string itemCode, short unitId,
            decimal quantity, decimal baseUnitQuantity, string description)
        {
            var line = lines.FirstOrDefault(x => x.Id == lineId);

            line.Update(itemId, itemCode, unitId, quantity, baseUnitQuantity, description);

            lines.Add(line);
        }

        public void DeleteLine(long lineId)
        {
            var line = lines.FirstOrDefault(x => x.Id == lineId);

            if (line is null)
                return;

            lines.Remove(line);
        }

        public void AddClaim(string key, string value)
        {
            var claim = new WarehouseTransferClaim(Id, key, value);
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

        public void SetIssueId(long issueId)
        {
            WarehouseIssueId = issueId;
            RaiseUpdatedEvent();
        }

        public void SetReceiptId(long receiptId)
        {
            WarehouseReceiptId = receiptId;
            RaiseUpdatedEvent();
        }

        public void FinalizeCreation()
        {
            RaiseCreatedEvent();
        }

        public void FinalizeUpdate()
        {
            RaiseUpdatedEvent();
        }
    }
}
