using App.Core.ApplicationsServices;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Units;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Common.Items.Commands
{
    public class CreateItemCommand : ICommand<int>
    {
        public CreateItemCommand(string code, string title, ItemType type, short primaryUnitId,
            decimal defaultTaxPercent, decimal defaultDutyPercent, bool isExemptFromPurchaseTaxesAndDuties,
            bool isExemptFromSalesTaxesAndDuties, decimal? minimumStockLevel, decimal? maximumStockLevel,
            string description, bool isActive, short? defaultStockId,
            List<(string code, short? unitId)> extraCodes, List<(short unitId, decimal conversionRate)> extraUnits)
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
            DefaultStockId = defaultStockId;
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
        public short? DefaultStockId { get; set; }
        public List<(string code, short? unitId)> ExtraCodes { get; set; }
        public List<(short unitId, decimal conversionRate)> ExtraUnits { get; set; }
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

            var id = await itemsRepository.GenerateNextIdAsync(cancellationToken);

            var item = new Item(id, command.Code, command.Title, command.Type, command.PrimaryUnitId, command.DefaultTaxPercent,
                command.DefaultDutyPercent, command.IsExemptFromPurchaseTaxesAndDuties, command.IsExemptFromSalesTaxesAndDuties, 
                command.MinimumStockLevel, command.MaximumStockLevel, command.Description, command.IsActive, command.DefaultStockId, 
                command.ExtraCodes, command.ExtraUnits);

            await itemsRepository.AddAsync(item, cancellationToken);

            return id;
        }
    }
}
