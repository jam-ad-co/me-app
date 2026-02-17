using App.Core.Domain.Common.Items;
using App.Core.Domain.Inventory.WarehouseIssues;
using App.Core.Domain.Inventory.WarehouseReceipts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Extensions.Collections;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Inventory.WarehouseIssues.Commands
{
    public class CreateWarehouseIssueCommand : ICommand<long>
    {
        public CreateWarehouseIssueCommand(WarehouseIssueType type, long number,
            short warehouseId, DateOnly issueDate, string description, List<Line> lines = null, List<Claim> claims = null)
        {
            Type = type;
            Number = number;
            WarehouseId = warehouseId;
            IssueDate = issueDate;
            Description = description;
            Lines = lines ?? [];
            Claims = claims ?? [];
        }

        public WarehouseIssueType Type { get; set; }
        public long Number { get; set; }
        public short WarehouseId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }

        public List<Line> Lines { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public class Line
        {
            public Line(int itemId, string itemCode, short unitId, decimal quantity, decimal unitPrice, decimal discountAmount,
                decimal taxAmount, decimal dutyAmount, decimal additionAmount, string description)
            {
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
            }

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

    public class CreateWarehouseIssueCommandHandler : ApplicationCommandHandler<CreateWarehouseIssueCommand, long>
    {
        private readonly IWarehouseIssueRepository warehouseIssueRepository;
        private readonly IItemsRepository itemRepository;

        public CreateWarehouseIssueCommandHandler(IWarehouseIssueRepository warehouseIssueRepository,
            IItemsRepository itemRepository)
        {
            this.warehouseIssueRepository = warehouseIssueRepository;
            this.itemRepository = itemRepository;
        }

        public override async Task<long> HandleAsync(CreateWarehouseIssueCommand command, CancellationToken cancellationToken = default)
        {
            //TODO: check StocktakingConflict

            var items = await itemRepository.FindByIdsAsync(command.Lines.Select(x => x.ItemId));

            if (command.Lines.FindMissingBy(line => line.ItemId, items, item => item.Id).Any())
                throw BadRequestException.Create("برخی از کالاهای ارسالی معتبر نیست.");

            if (items.Any(x => x.Type != ItemType.Good))
                throw BadRequestException.Create("فقط برای کالاها امکان ثبت رسید انبار وجود دارد.");

            command.Number = await warehouseIssueRepository.ValidateOrGenerateNumber(FiscalPeriodId, command.Number, cancellationToken);

            var id = await warehouseIssueRepository.GenerateNextIdAsync(cancellationToken);

            var warehouseIssue = new WarehouseIssue(id, command.Type, command.Number,
                command.WarehouseId, command.IssueDate, command.Description, FiscalPeriodId, 
                IssuerSystem.Self, null, null);

            AddLines(command, items, warehouseIssue);

            AddClaims(command, warehouseIssue);

            warehouseIssue.FinalizeCreation();

            await warehouseIssueRepository.AddAsync(warehouseIssue, cancellationToken);

            return id;
        }

        private void AddClaims(CreateWarehouseIssueCommand command, WarehouseIssue warehouseIssue)
        {
            foreach (var claim in command.Claims)
                warehouseIssue.AddClaim(claim.Key, claim.Value);
        }

        private void AddLines(CreateWarehouseIssueCommand command, IReadOnlyList<Item> items, WarehouseIssue warehouseIssue)
        {
            foreach (var line in command.Lines)
            {
                var item = items.FirstOrDefault(x => x.Id == line.ItemId);
                var unit = item.Units.FirstOrDefault(x => x.UnitId == line.UnitId);

                var baseUnitQuantity = line.Quantity * unit.ConversionRate;

                warehouseIssue.AddLine(line.ItemId, line.ItemCode, line.UnitId, line.Quantity, 
                    baseUnitQuantity, line.UnitPrice, line.DiscountAmount, line.TaxAmount, 
                    line.DutyAmount, line.AdditionAmount, line.Description);
            }
        }
    }
}
