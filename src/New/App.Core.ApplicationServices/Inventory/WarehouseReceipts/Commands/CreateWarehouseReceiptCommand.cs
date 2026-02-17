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
    public class CreateWarehouseReceiptCommand : ICommand<long>
    {
        public CreateWarehouseReceiptCommand(WarehouseReceiptType type, long number, string secondaryNumber,
            short warehouseId, DateOnly issueDate, string description, List<Line> lines = null, List<Claim> claims = null)
        {
            Type = type;
            Number = number;
            SecondaryNumber = secondaryNumber;
            WarehouseId = warehouseId;
            IssueDate = issueDate;
            Description = description;
            Lines = lines ?? [];
            Claims = claims ?? [];
        }

        public WarehouseReceiptType Type { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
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

    public class CreateWarehouseReceiptCommandHandler : ApplicationCommandHandler<CreateWarehouseReceiptCommand, long>
    {
        private readonly IWarehouseReceiptRepository warehouseReceiptRepository;
        private readonly IItemsRepository itemRepository;

        public CreateWarehouseReceiptCommandHandler(IWarehouseReceiptRepository warehouseReceiptRepository,
            IItemsRepository itemRepository)
        {
            this.warehouseReceiptRepository = warehouseReceiptRepository;
            this.itemRepository = itemRepository;
        }

        public override async Task<long> HandleAsync(CreateWarehouseReceiptCommand command, CancellationToken cancellationToken = default)
        {
            if (command.Type == WarehouseReceiptType.Opening
                && await warehouseReceiptRepository.ExistsOpeningForYearAsync(FiscalPeriodId, command.WarehouseId, cancellationToken))
                throw WarehouseReceiptExceptions.OpeningReceiptAlreadyExistsException();

            if (await warehouseReceiptRepository.HasStocktakingConflictAsync(command.IssueDate, command.WarehouseId, cancellationToken))
                throw WarehouseReceiptExceptions.StocktakingConflictException();

            var items = await itemRepository.FindByIdsAsync(command.Lines.Select(x => x.ItemId));

            if (command.Lines.FindMissingBy(line => line.ItemId, items, item => item.Id).Any())
                throw BadRequestException.Create("برخی از کالاهای ارسالی معتبر نیست.");

            if (items.Any(x => x.Type != ItemType.Good))
                throw BadRequestException.Create("فقط برای کالاها امکان ثبت رسید انبار وجود دارد.");

            command.Number = await warehouseReceiptRepository.ValidateOrGenerateNumber(FiscalPeriodId, command.Number, cancellationToken);

            var id = await warehouseReceiptRepository.GenerateNextIdAsync(cancellationToken);

            var warehouseReceipt = new WarehouseReceipt(id, command.Type, command.Number, command.SecondaryNumber,
                command.WarehouseId, command.IssueDate, command.Description, FiscalPeriodId, IssuerSystem.Self, null, null);

            AddLines(command, items, warehouseReceipt);

            AddClaims(command, warehouseReceipt);

            warehouseReceipt.FinalizeCreation();

            await warehouseReceiptRepository.AddAsync(warehouseReceipt, cancellationToken);

            return id;
        }

        private void AddClaims(CreateWarehouseReceiptCommand command, WarehouseReceipt warehouseReceipt)
        {
            foreach (var claim in command.Claims)
                warehouseReceipt.AddClaim(claim.Key, claim.Value);
        }

        private void AddLines(CreateWarehouseReceiptCommand command, IReadOnlyList<Item> items, WarehouseReceipt warehouseReceipt)
        {
            foreach (var line in command.Lines)
            {
                var item = items.FirstOrDefault(x => x.Id == line.ItemId);
                var unit = item.Units.FirstOrDefault(x => x.UnitId == line.UnitId);

                var baseUnitQuantity = line.Quantity * unit.ConversionRate;
                warehouseReceipt.AddLine(line.ItemId, line.ItemCode, line.UnitId, line.Quantity, baseUnitQuantity, line.UnitPrice,
                    line.DiscountAmount, line.TaxAmount, line.DutyAmount, line.AdditionAmount, line.Description);
            }
        }
    }
}
