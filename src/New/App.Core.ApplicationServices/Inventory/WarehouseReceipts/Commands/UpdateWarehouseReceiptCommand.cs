using App.Core.Domain.Common.Items;
using App.Core.Domain.Inventory.WarehouseReceipts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Extensions.Collections;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Inventory.WarehouseReceipts.Commands
{
    public class UpdateWarehouseReceiptCommand : ICommand
    {
        public UpdateWarehouseReceiptCommand(long id, WarehouseReceiptType type, long number, string secondaryNumber,
            short warehouseId, DateOnly issueDate, string description, int? version, List<Line> lines = null, List<Claim> claims = null)
        {
            Id = id;
            Type = type;
            Number = number;
            SecondaryNumber = secondaryNumber;
            WarehouseId = warehouseId;
            IssueDate = issueDate;
            Description = description;
            Version = version;
            Lines = lines ?? [];
            Claims = claims ?? [];
        }

        public long Id { get; set; }
        public WarehouseReceiptType Type { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public short WarehouseId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public int? Version { get; set; }
        public List<Line> Lines { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public class Line
        {
            public Line(long id, int itemId, string itemCode, short unitId, decimal quantity, decimal unitPrice, decimal discountAmount,
                decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description, ChangeType changeType)
            {
                Id = id;
                ItemId = itemId;
                ItemCode = itemCode;
                UnitId = unitId;
                Quantity = quantity;
                UnitPrice = unitPrice;
                DiscountAmount = discountAmount;
                TaxAmount = taxAmount;
                DutyAmount = dutyAmount;
                AdditionAmount = additionAmount;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public int ItemId { get; set; }
            public string ItemCode { get; set; }
            public short UnitId { get; set; }
            public decimal Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal DiscountAmount { get; set; }
            public decimal TaxAmount { get; set; }
            public decimal DutyAmount { get; set; }
            public decimal AdditionAmount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class Claim
        {
            public Claim(long id, string key, string value, ChangeType changeType)
            {
                Id = id;
                Key = key;
                Value = value;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public string Key { get; set; }
            public string Value { get; set; }
            public ChangeType ChangeType { get; set; }
        }
    }

    public class UpdateWarehouseReceiptCommandHandler : ApplicationCommandHandler<UpdateWarehouseReceiptCommand>
    {
        private readonly IWarehouseReceiptRepository warehouseReceiptRepository;
        private readonly IItemsRepository itemRepository;

        public UpdateWarehouseReceiptCommandHandler(IWarehouseReceiptRepository warehouseReceiptRepository,
            IItemsRepository itemRepository)
        {
            this.warehouseReceiptRepository = warehouseReceiptRepository;
            this.itemRepository = itemRepository;
        }

        public override async Task HandleAsync(UpdateWarehouseReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var warehouseReceipt = await warehouseReceiptRepository.FindByIdAsync(command.Id, cancellationToken);
            if (warehouseReceipt == null)
                throw new NotFoundException();

            warehouseReceipt.EnsureVersionUnchanged(command.Version);

            if (warehouseReceipt.Type != command.Type
                && command.Type == WarehouseReceiptType.Opening
                && await warehouseReceiptRepository.ExistsOpeningForYearAsync(FiscalPeriodId, command.WarehouseId, cancellationToken))
                throw WarehouseReceiptExceptions.OpeningReceiptAlreadyExistsException();

            if (command.WarehouseId != warehouseReceipt.WarehouseId || command.IssueDate != warehouseReceipt.IssueDate)
                if (await warehouseReceiptRepository.HasStocktakingConflictAsync(warehouseReceipt.IssueDate, warehouseReceipt.WarehouseId, cancellationToken))
                    throw WarehouseReceiptExceptions.StocktakingConflictException();

            if (await warehouseReceiptRepository.HasStocktakingConflictAsync(warehouseReceipt.IssueDate, warehouseReceipt.WarehouseId, cancellationToken))
                throw WarehouseReceiptExceptions.StocktakingConflictException();

            var items = await itemRepository.FindByIdsAsync(command.Lines.Select(x => x.ItemId));

            if (command.Lines.FindMissingBy(line => line.ItemId, items, item => item.Id).Any())
                throw BadRequestException.Create("برخی از کالاهای ارسالی معتبر نیست.");

            if (items.Any(x => x.Type != ItemType.Good))
                throw BadRequestException.Create("فقط برای کالاها امکان ثبت رسید انبار وجود دارد.");

            command.Number = await warehouseReceiptRepository.EnsureValidNumberAsync(warehouseReceipt, FiscalPeriodId, command.Number, cancellationToken);

            warehouseReceipt.Update(command.Type, command.Number, command.SecondaryNumber, command.WarehouseId,
                command.IssueDate, command.Description, null, null);

            UpdateLines(command, warehouseReceipt, items);

            UpdateClaims(command, warehouseReceipt);

            warehouseReceipt.FinalizeUpdate();
        }

        private void UpdateClaims(UpdateWarehouseReceiptCommand command, WarehouseReceipt warehouseReceipt)
        {
            foreach (var claim in command.Claims)
            {
                if (claim.ChangeType == ChangeType.Added)
                    warehouseReceipt.AddClaim(claim.Key, claim.Value);
                else if (claim.ChangeType == ChangeType.Updated)
                    warehouseReceipt.UpdateClaim(claim.Id, claim.Key, claim.Value);
                if (claim.ChangeType == ChangeType.Deleted)
                    warehouseReceipt.DeleteClaim(claim.Id);
            }
        }

        private void UpdateLines(UpdateWarehouseReceiptCommand command, WarehouseReceipt warehouseReceipt, IReadOnlyList<Item> items)
        {
            foreach (var line in command.Lines)
            {
                var item = items.FirstOrDefault(x => x.Id == line.ItemId);
                var unit = item.Units.FirstOrDefault(x => x.UnitId == line.UnitId);

                var baseUnitQuantity = line.Quantity * unit.ConversionRate;

                if (line.ChangeType == ChangeType.Added)
                {
                    warehouseReceipt.AddLine(line.ItemId, line.ItemCode, line.UnitId, line.Quantity, baseUnitQuantity, line.UnitPrice,
                        line.DiscountAmount, line.TaxAmount, line.DutyAmount, line.AdditionAmount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Updated)
                {
                    warehouseReceipt.UpdateLine(line.Id, line.ItemId, line.ItemCode, line.UnitId, line.Quantity, baseUnitQuantity, line.UnitPrice,
                        line.DiscountAmount, line.TaxAmount, line.DutyAmount, line.AdditionAmount, line.Description);
                }
                else if (line.ChangeType == ChangeType.Deleted)
                {
                    warehouseReceipt.DeleteLine(line.Id);
                }
            }
        }
    }
}
