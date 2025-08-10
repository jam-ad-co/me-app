using App.Core.Domain.Common.Items;
using App.Core.Domain.Common.Units;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;

namespace App.Core.ApplicationServices.Common.Items.Commands
{
    public class UpdateItemCommand : ICommand
    {
        public UpdateItemCommand(int id, string code, string title, short primaryUnitId,
            decimal defaultTaxPercent, decimal defaultDutyPercent, bool isExemptFromPurchaseTaxesAndDuties, bool isExemptFromSalesTaxesAndDuties,
            decimal? minimumStockLevel, decimal? maximumStockLevel, string description, bool isActive, short? defaultWarehouseId,
            List<ExtraCode> extraCodes, List<ExtraUnit> extraUnits, int version)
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
            DefaultWarehouseId = defaultWarehouseId;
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
        public short? DefaultWarehouseId { get; set; }
        public List<ExtraCode> ExtraCodes { get; set; }
        public List<ExtraUnit> ExtraUnits { get; set; }
        public int Version { get; set; }

        public record ExtraCode(int Id, string Code, short? UnitId, ChangeType ChangeType);
        public record ExtraUnit(int Id, short UnitId, decimal ConversionRate, ChangeType ChangeType);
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
                command.MinimumStockLevel, command.MaximumStockLevel, command.Description, command.IsActive, command.DefaultWarehouseId);

            foreach (var entry in command.ExtraCodes)
            {
                if (entry.ChangeType == ChangeType.Added)
                    item.AddExtraCode(entry.Code, entry.UnitId);

                else if (entry.ChangeType == ChangeType.Updated)
                    item.UpdateExtraCode(entry.Id, entry.Code, entry.UnitId);

                else if (entry.ChangeType == ChangeType.Deleted)
                    item.DeleteExtraCode(entry.Id);
            }

            foreach (var entry in command.ExtraUnits)
            {
                if (entry.ChangeType == ChangeType.Added)
                    item.AddExtraUnit(entry.UnitId, entry.ConversionRate);

                else if (entry.ChangeType == ChangeType.Updated)
                    item.UpdateExtraUnit(entry.Id, entry.UnitId, entry.ConversionRate);

                else if (entry.ChangeType == ChangeType.Deleted)
                    item.DeleteExtraUnit(entry.Id);
            }

            item.FinalizeUpdate();

            await itemsRepository.UpdateAsync(item, cancellationToken);
        }
    }
}
