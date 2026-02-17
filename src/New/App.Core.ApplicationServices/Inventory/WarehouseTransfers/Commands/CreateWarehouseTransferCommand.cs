using App.Core.Domain.Common.Items;
using App.Core.Domain.Inventory.WarehouseTransfers;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Extensions.Collections;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Inventory.WarehouseTransfers.Commands
{
    public class CreateWarehouseTransferCommand : ICommand<long>
    {
        public CreateWarehouseTransferCommand(long number, short fromWarehouseId, short toWarehouseId,
            DateOnly issueDate, string description, List<Line> lines = null, List<Claim> claims = null)
        {
            Number = number;
            FromWarehouseId = fromWarehouseId;
            ToWarehouseId = toWarehouseId;
            IssueDate = issueDate;
            Description = description;
            Lines = lines ?? [];
            Claims = claims ?? [];
        }

        public long Number { get; set; }
        public short FromWarehouseId { get; set; }
        public short ToWarehouseId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }

        public List<Line> Lines { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public class Line
        {
            public Line(int itemId, string itemCode, short unitId, decimal quantity, string description)
            {
                ItemId = itemId;
                ItemCode = itemCode;
                UnitId = unitId;
                Quantity = quantity;
                Description = description;
            }

            public int ItemId { get; set; }
            public string ItemCode { get; set; }
            public short UnitId { get; set; }
            public decimal Quantity { get; set; }
            public string Description { get; set; }
        }

        public class Claim
        {
            public Claim(string key, string value)
            {
                Key = key;
                Value = value;
            }

            public string Key { get; set; }
            public string Value { get; set; }
        }
    }

    public class CreateWarehouseTransferCommandHandler : ApplicationCommandHandler<CreateWarehouseTransferCommand, long>
    {
        private readonly IWarehouseTransferRepository warehouseTransferRepository;
        private readonly IItemsRepository itemRepository;

        public CreateWarehouseTransferCommandHandler(IWarehouseTransferRepository warehouseTransferRepository,
            IItemsRepository itemRepository)
        {
            this.warehouseTransferRepository = warehouseTransferRepository;
            this.itemRepository = itemRepository;
        }
        public override async Task<long> HandleAsync(CreateWarehouseTransferCommand command, CancellationToken cancellationToken = default)
        {
            //TODO: check StocktakingConflict

            var items = await itemRepository.FindByIdsAsync(command.Lines.Select(x => x.ItemId));

            if (command.Lines.FindMissingBy(line => line.ItemId, items, item => item.Id).Any())
                throw BadRequestException.Create("برخی از کالاهای ارسالی معتبر نیست.");

            if (items.Any(x => x.Type != ItemType.Good))
                throw BadRequestException.Create("فقط برای کالاها امکان ثبت رسید انبار وجود دارد.");

            command.Number = await warehouseTransferRepository.ValidateOrGenerateNumber(FiscalPeriodId, command.Number, cancellationToken);

            var id = await warehouseTransferRepository.GenerateNextIdAsync(cancellationToken);

            var warehouseTransfer = new WarehouseTransfer(id, command.Number, command.FromWarehouseId,
                command.ToWarehouseId, command.IssueDate, command.Description, FiscalPeriodId);

            AddLines(command, items, warehouseTransfer);

            AddClaims(command, warehouseTransfer);

            warehouseTransfer.FinalizeCreation();

            await warehouseTransferRepository.AddAsync(warehouseTransfer, cancellationToken);

            return id;
        }

        private void AddClaims(CreateWarehouseTransferCommand command, WarehouseTransfer warehouseTransfer)
        {
            foreach (var claim in command.Claims)
                warehouseTransfer.AddClaim(claim.Key, claim.Value);
        }

        private void AddLines(CreateWarehouseTransferCommand command, IReadOnlyList<Item> items, WarehouseTransfer warehouseTransfer)
        {
            foreach (var line in command.Lines)
            {
                var item = items.FirstOrDefault(x => x.Id == line.ItemId);
                var unit = item.Units.FirstOrDefault(x => x.UnitId == line.UnitId);

                var baseUnitQuantity = line.Quantity * unit.ConversionRate;

                warehouseTransfer.AddLine(line.ItemId, line.ItemCode, line.UnitId,
                    line.Quantity, baseUnitQuantity, line.Description);
            }
        }
    }
}
