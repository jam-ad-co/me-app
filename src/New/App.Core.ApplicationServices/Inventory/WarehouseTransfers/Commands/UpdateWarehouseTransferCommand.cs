using App.Core.Domain.Common.Items;
using App.Core.Domain.Inventory.WarehouseTransfers;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Extensions.Collections;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Inventory.WarehouseTransfers.Commands
{
    public class UpdateWarehouseTransferCommand : ICommand
    {
        public UpdateWarehouseTransferCommand(long id, long number, short fromWarehouseId, short toWarehouseId,
            DateOnly issueDate, string description, int? version, List<Line> lines = null, List<Claim> claims = null)
        {
            Id = id;
            Number = number;
            FromWarehouseId = fromWarehouseId;
            ToWarehouseId = toWarehouseId;
            IssueDate = issueDate;
            Description = description;
            Version = version;
            Lines = lines ?? [];
            Claims = claims ?? [];
        }

        public long Id { get; set; }
        public long Number { get; set; }
        public short FromWarehouseId { get; set; }
        public short ToWarehouseId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public int? Version { get; set; }

        public List<Line> Lines { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public class Line
        {
            public Line(long id, int itemId, string itemCode, short unitId, decimal quantity, string description, ChangeType changeType)
            {
                Id = id;
                ItemId = itemId;
                ItemCode = itemCode;
                UnitId = unitId;
                Quantity = quantity;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public int ItemId { get; set; }
            public string ItemCode { get; set; }
            public short UnitId { get; set; }
            public decimal Quantity { get; set; }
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

    public class UpdateWarehouseTransferCommandHandler : ApplicationCommandHandler<UpdateWarehouseTransferCommand>
    {
        private readonly IWarehouseTransferRepository warehouseTransferRepository;
        private readonly IItemsRepository itemRepository;

        public UpdateWarehouseTransferCommandHandler(IWarehouseTransferRepository warehouseTransferRepository,
            IItemsRepository itemRepository)
        {
            this.warehouseTransferRepository = warehouseTransferRepository;
            this.itemRepository = itemRepository;
        }

        public override async Task HandleAsync(UpdateWarehouseTransferCommand command, CancellationToken cancellationToken = default)
        {
            var warehouseTransfer = await warehouseTransferRepository.FindByIdAsync(command.Id, cancellationToken);
            if (warehouseTransfer == null)
                throw new NotFoundException();

            warehouseTransfer.EnsureVersionUnchanged(command.Version);

            //TODO: check StocktakinhConflict

            var items = await itemRepository.FindByIdsAsync(command.Lines.Select(x => x.ItemId));

            if (command.Lines.FindMissingBy(line => line.ItemId, items, item => item.Id).Any())
                throw BadRequestException.Create("برخی از کالاهای ارسالی معتبر نیست.");

            if (items.Any(x => x.Type != ItemType.Good))
                throw BadRequestException.Create("فقط برای کالاها امکان ثبت رسید انبار وجود دارد.");

            command.Number = await warehouseTransferRepository.EnsureValidNumberAsync(warehouseTransfer, FiscalPeriodId, command.Number, cancellationToken);

            warehouseTransfer.Update(command.Number, command.FromWarehouseId, command.ToWarehouseId, 
                command.IssueDate, command.Description, FiscalPeriodId);

            UpdateLines(command, warehouseTransfer, items);

            UpdateClaims(command, warehouseTransfer);

            warehouseTransfer.FinalizeUpdate();
        }

        private void UpdateClaims(UpdateWarehouseTransferCommand command, WarehouseTransfer warehouseTransfer)
        {
            foreach (var claim in command.Claims)
            {
                if (claim.ChangeType == ChangeType.Added)
                    warehouseTransfer.AddClaim(claim.Key, claim.Value);
                else if (claim.ChangeType == ChangeType.Updated)
                    warehouseTransfer.UpdateClaim(claim.Id, claim.Key, claim.Value);
                if (claim.ChangeType == ChangeType.Deleted)
                    warehouseTransfer.DeleteClaim(claim.Id);
            }
        }

        private void UpdateLines(UpdateWarehouseTransferCommand command, WarehouseTransfer warehouseTransfer, IReadOnlyList<Item> items)
        {
            foreach (var line in command.Lines)
            {
                var item = items.FirstOrDefault(x => x.Id == line.ItemId);
                var unit = item.Units.FirstOrDefault(x => x.UnitId == line.UnitId);

                var baseUnitQuantity = line.Quantity * unit.ConversionRate;

                if (line.ChangeType == ChangeType.Added)
                {
                    warehouseTransfer.AddLine(line.ItemId, line.ItemCode, line.UnitId,
                        line.Quantity, baseUnitQuantity, line.Description);
                }
                else if (line.ChangeType == ChangeType.Updated)
                {
                    warehouseTransfer.UpdateLine(line.Id, line.ItemId, line.ItemCode, line.UnitId,
                        line.Quantity, baseUnitQuantity, line.Description);
                }
                else if (line.ChangeType == ChangeType.Deleted)
                {
                    warehouseTransfer.DeleteLine(line.Id);
                }
            }
        }
    }
}
