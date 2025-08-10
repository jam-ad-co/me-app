using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Units;
using App.Framework.ApplicationServices;
using App.Framework.Extensions.Collections;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Items.Commands
{
    public class CreateItemCommand : ICommand<int>
    {
        public CreateItemCommand(string code, string title, ItemType type, short primaryUnitId,
            decimal defaultTaxPercent, decimal defaultDutyPercent, bool isExemptFromPurchaseTaxesAndDuties,
            bool isExemptFromSalesTaxesAndDuties, decimal? minimumStockLevel, decimal? maximumStockLevel,
            string description, bool isActive, short? defaultWarehouseId,
            List<ExtraCode> extraCodes, List<ExtraUnit> extraUnits)
        {
            Code = code;
            Title = title;
            Type = type;
            PrimaryUnitId = primaryUnitId;
            DefaultTaxPercent = defaultTaxPercent;
            DefaultDutyPercent = defaultDutyPercent;
            IsExemptFromPurchaseTaxesAndDuties = isExemptFromPurchaseTaxesAndDuties;
            IsExemptFromSalesTaxesAndDuties = isExemptFromSalesTaxesAndDuties;
            MinimumStockLevel = minimumStockLevel;
            MaximumStockLevel = maximumStockLevel;
            Description = description;
            IsActive = isActive;
            DefaultWarehouseId = defaultWarehouseId;
            ExtraCodes = extraCodes ?? [];
            ExtraUnits = extraUnits ?? [];
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public ItemType Type { get; set; }
        public short PrimaryUnitId { get; set; }
        public decimal DefaultTaxPercent { get; set; }
        public decimal DefaultDutyPercent { get; set; }
        public bool IsExemptFromPurchaseTaxesAndDuties { get; set; }
        public bool IsExemptFromSalesTaxesAndDuties { get; set; }
        public decimal? MinimumStockLevel { get; }
        public decimal? MaximumStockLevel { get; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public short? DefaultWarehouseId { get; set; }
        public List<ExtraCode> ExtraCodes { get; set; }
        public List<ExtraUnit> ExtraUnits { get; set; }

        public record ExtraCode(string Code, short? UnitId);
        public record ExtraUnit(short UnitId, decimal ConversionRate);
    }

    public class CreateItemCommandHandler : ApplicationCommandHandler<CreateItemCommand, int>
    {
        private readonly IItemsRepository itemsRepository;
        private readonly IUnitsRepository unitsRepository;

        public CreateItemCommandHandler(IItemsRepository itemsRepository, IUnitsRepository unitsRepository)
        {
            this.itemsRepository = itemsRepository;
            this.unitsRepository = unitsRepository;
        }

        public override async Task<int> HandleAsync(CreateItemCommand command, CancellationToken cancellationToken = default)
        {
            // TODO: add checking for code dupliation
            // TODO: check stock is exists
            // TODO: check group exists
            // TODO: check units exists

            command.ExtraCodes.RemoveDuplicatesBy(x => x.Code);
            command.ExtraUnits.RemoveDuplicatesBy(x => x.UnitId);

            var id = await itemsRepository.GenerateNextIdAsync(cancellationToken);

            var item = new Item(id, command.Code, command.Title, command.Type, command.PrimaryUnitId, command.DefaultTaxPercent,
                command.DefaultDutyPercent, command.IsExemptFromPurchaseTaxesAndDuties, command.IsExemptFromSalesTaxesAndDuties, 
                command.MinimumStockLevel, command.MaximumStockLevel, command.Description, command.IsActive, command.DefaultWarehouseId);

            foreach (var entry in command.ExtraCodes)
                item.AddExtraCode(entry.Code, entry.UnitId);

            foreach (var entry in command.ExtraUnits)
                item.AddExtraUnit(entry.UnitId, entry.ConversionRate);

            item.FinalizeCreation();

            await itemsRepository.AddAsync(item, cancellationToken);

            return id;
        }
    }
}
