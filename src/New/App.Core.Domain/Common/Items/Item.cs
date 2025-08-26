using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.Items
{
    public class Item : VersionableAuditableApplicationAggregateRoot<Item, int>
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;
        public const int DescriptionMaxLength = 1024;

        private List<ItemCode> codes = [];
        private List<ItemUnit> units = [];
        private List<ItemOpening> openings = [];

        private Item() 
        {
        }

        public Item(int id, string code, string title, ItemType type, short baseUnitId,
            decimal defaultTaxPercent, decimal defaultDutyPercent, bool isExemptFromPurchaseTaxesAndDuties, bool isExemptFromSalesTaxesAndDuties, 
            decimal? minimumStockLevel, decimal? maximumStockLevel, string description, bool isActive, short? defaultWarehouseId)
        {
            Id = id;
            Code = code;
            Title = title;
            Type = type;
            BaseUnitId = baseUnitId;
            DefaultTaxPercent = defaultTaxPercent;
            DefaultDutyPercent = defaultDutyPercent;
            IsExemptFromPurchaseTaxesAndDuties = isExemptFromPurchaseTaxesAndDuties;
            IsExemptFromSalesTaxesAndDuties = isExemptFromSalesTaxesAndDuties;
            Description = description;
            IsActive = isActive;

            if (Type == ItemType.Service)
            {
                MinimumStockLevel = null;
                MaximumStockLevel = null;
                DefaultWarehouseId = null;
            }
            else
            {
                MinimumStockLevel = minimumStockLevel;
                MaximumStockLevel = maximumStockLevel;
                DefaultWarehouseId = defaultWarehouseId;
            }

            codes.Add(new(Id, Code, BaseUnitId, true));

            units.Add(new(Id, BaseUnitId, 1, true));
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public ItemType Type { get; private set; }
        public short? GroupId { get; private set; }
        public short BaseUnitId { get; private set; }
        public short? DefaultWarehouseId { get; private set; }
        public decimal DefaultTaxPercent { get; private set; }
        public decimal DefaultDutyPercent { get; private set; }
        public bool IsExemptFromPurchaseTaxesAndDuties { get; private set; }
        public bool IsExemptFromSalesTaxesAndDuties { get; private set; }
        public decimal? MinimumStockLevel { get; private set; }
        public decimal? MaximumStockLevel { get; private set; }
        public string Description { get; private set; }
        public bool IsActive { get; private set; }

        public IReadOnlyCollection<ItemCode> Codes => codes;
        public IReadOnlyCollection<ItemUnit> Units => units;
        public IReadOnlyCollection<ItemOpening> Openings => openings;

       
        public void Update(string code, string title, short primaryUnitId,
            decimal defaultTaxPercent, decimal defaultDutyPercent, bool isExemptFromPurchaseTaxesAndDuties, bool isExemptFromSalesTaxesAndDuties, 
            decimal? minimumStockLevel, decimal? maximumStockLevel, string description, bool isActive, short? defaultWarehouseId)
        {      
            if (Code != code) 
            {
                
                var newPrimaryCode = codes.FirstOrDefault(x => x.Code == code);
                var oldPrimaryCode = codes.FirstOrDefault(x => x.Code == Code);
                
                if (newPrimaryCode is not null)
                    codes.Remove(newPrimaryCode);

                if (oldPrimaryCode is not null)
                    codes.Remove(oldPrimaryCode);

                codes.Add(new(Id, code, primaryUnitId, true));
            }

            if (BaseUnitId != primaryUnitId) 
            {
                var oldPrimaryUnit = units.FirstOrDefault(x => x.UnitId == BaseUnitId);
                var newPrimaryUnit = units.FirstOrDefault(x => x.UnitId == primaryUnitId);

                if(oldPrimaryUnit is not null)
                    units.Remove(oldPrimaryUnit);

                if (newPrimaryUnit is not null)
                    units.Remove(newPrimaryUnit);

                units.Add(new(Id, primaryUnitId, 1, true));
            }

            Code = code;
            Title = title;
            BaseUnitId = primaryUnitId;
            DefaultTaxPercent = defaultTaxPercent;
            DefaultDutyPercent = defaultDutyPercent;
            IsExemptFromPurchaseTaxesAndDuties = isExemptFromPurchaseTaxesAndDuties;
            IsExemptFromSalesTaxesAndDuties = isExemptFromSalesTaxesAndDuties;
            Description = description;
            IsActive = isActive;

            if (Type == ItemType.Good)
            {
                MinimumStockLevel = minimumStockLevel;
                MaximumStockLevel = maximumStockLevel;
                DefaultWarehouseId = defaultWarehouseId;
            }
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }

        public void AddExtraCode(string code, short? unitId) 
        {
            if (Code == code)
                return;

            if (codes.Any(x => x.Code == code))
                return;

            codes.Add(new(Id, code, unitId, false));
        }

        public void UpdateExtraCode(long entryId, string code, short? unitId)
        {
            if(Code == code) 
                return;

            var entry = codes.FirstOrDefault(x => x.Id == entryId);

            if (entry == null)
                return;

            entry.Update(code, unitId, false);
        }

        public void DeleteExtraCode(long entryId)
        {
            var entry = codes.FirstOrDefault(x => x.Id == entryId);
            if (entry == null)
                return;

            codes.Remove(entry);
        }

        public void AddExtraUnit(short unitId, decimal conversionRate) 
        {
            if(BaseUnitId == unitId) 
                return;

            if (Units.Any(x => x.UnitId == unitId))
                return;

            units.Add(new(Id, unitId, conversionRate, false));
        }

        public void UpdateExtraUnit(long entryId, short unitId, decimal conversionRate)
        {
            var entry = units.FirstOrDefault(x => x.Id == entryId);

            if (entry == null || BaseUnitId == unitId)
                return;

            entry.Update(unitId, conversionRate, false);
        }

        public void DeleteExtraUnit(long entryId)
        {
            var entry = units.FirstOrDefault(x => x.Id == entryId);
            if (entry == null)
                return;

            units.Remove(entry);
        }

        public void AddOrUpdateOpeningBalance(short fiscalPeriodId, short warehouseId, decimal quantity, decimal purchasePrice)
        {
            var opening = openings.FirstOrDefault(x => x.FiscalPeriodId == fiscalPeriodId
                && x.WarehouseId == warehouseId);

            if (opening == null)
            {
                opening = new ItemOpening(Id, fiscalPeriodId, warehouseId, quantity, purchasePrice, false);
                openings.Add(opening);
            }
            else 
                opening.Update(quantity, purchasePrice);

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
