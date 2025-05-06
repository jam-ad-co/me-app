using App.Core.ApplicationsServices;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Units;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.Items.Commands
{
    public class UpdateItemCommand : ICommand
    {
        public UpdateItemCommand(int id, string code, string title, short primaryUnitId, decimal defaultTaxPercent, decimal defaultDutyPercent, 
            bool isExemptFromPurchaseTaxesAndDuties, bool isExemptFromSalesTaxesAndDuties,
            decimal? minimumStockLevel, decimal? maximumStockLevel, string description, bool isActive, short? defaultStockId,
            List<(string code, short? unitId)> extraCodes, List<(short unitId, decimal conversionRate)> extraUnits, int version)
        {
            Id = id;
            Code = code;
            Title = title;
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
            Version = version;
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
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
        public int Version { get; set; }
    }

    public class UpdateItemCommandHandler : ApplicationCommandHandler<UpdateItemCommand>
    {
        private readonly IItemsRepository itemsRepository;
        private readonly IUnitsRepository unitsRepository;

        public UpdateItemCommandHandler(IItemsRepository itemsRepository, IUnitsRepository unitsRepository)
        {
            this.itemsRepository = itemsRepository;
            this.unitsRepository = unitsRepository;
        }

        public override async Task HandleAsync(UpdateItemCommand command, CancellationToken cancellationToken = default)
        {
            var item = await itemsRepository.GetAsync(command.Id, cancellationToken);
            item.IfNull().Throw<NotFoundException>();

            item.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            // TODO: add checking for code dupliation
            // TODO: check stock is exists
            // TODO: check group exists
            // TODO: check units exists

            item.Update(command.Code, command.Title, command.PrimaryUnitId, command.DefaultTaxPercent,
                command.DefaultDutyPercent, command.IsExemptFromPurchaseTaxesAndDuties, command.IsExemptFromSalesTaxesAndDuties,
                command.MinimumStockLevel, command.MaximumStockLevel, command.Description, command.IsActive, 
                command.DefaultStockId, command.ExtraCodes, command.ExtraUnits);

            await itemsRepository.UpdateAsync(item, cancellationToken);
        }
    }
}
