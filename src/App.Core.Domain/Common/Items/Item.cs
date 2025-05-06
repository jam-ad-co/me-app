using App.Core.Domain.Entites;
using App.Framework.Extensions.Collections;

namespace App.Core.Domain.Common.Items
{
    public class Item : AuditableVersionedApplicationAggregateRoot<Item, int>
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;
        public const int DescriptionMaxLength = 1024;

        private List<ItemCode> codes = [];
        private List<ItemUnit> units = [];

        private Item() 
        {
        }

        public Item(int id, string code, string title, ItemType type, short primaryUnitId,
            decimal defaultTaxPercent, decimal defaultDutyPercent, 
            bool isExemptFromPurchaseTaxesAndDuties, bool isExemptFromSalesTaxesAndDuties, 
            decimal? minimumStockLevel, decimal? maximumStockLevel, string description, bool isActive, short? defaultStockId,
            List<(string code, short? unitId)> extraCodes, List<(short unitId, decimal conversionRate)> extraUnits)
        {
            extraCodes.RemoveDuplicatesBy(x => x.code);
            extraUnits.RemoveDuplicatesBy(x => x.unitId);

            Id = id;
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
            DefaultStockId = type == ItemType.Service ? null : defaultStockId;

            codes.Add(new(Id, Code, PrimaryUnitId, true));
            foreach (var extraCode in extraCodes)
            {
                if (codes.Any(x => x.Code == extraCode.code))
                    continue;

                codes.Add(new ItemCode(Id, extraCode.code, extraCode.unitId, false));
            }

            units.Add(new(Id, PrimaryUnitId, 1, true));
            foreach (var extraUnit in extraUnits)
            {
                if (units.Any(x => x.UnitId == extraUnit.unitId))
                    continue;

                units.Add(new(Id, extraUnit.unitId, extraUnit.conversionRate, false));
            }

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public ItemType Type { get; private set; }
        public short? GroupId { get; private set; }
        public short PrimaryUnitId { get; private set; }
        public short? DefaultStockId { get; private set; }
        public decimal DefaultTaxPercent { get; private set; }
        public decimal DefaultDutyPercent { get; private set; }
        public bool IsExemptFromPurchaseTaxesAndDuties { get; private set; }
        public bool IsExemptFromSalesTaxesAndDuties { get; private set; }
        public decimal? MinimumStockLevel { get; private set; }
        public decimal? MaximumStockLevel { get; private set; }
        public string Description { get; private set; }
        public bool IsActive { get; private set; }

        public IReadOnlyList<ItemCode> Codes => codes;
        public IReadOnlyList<ItemUnit> Units => units;

       
        public void Update(string code, string title, short primaryUnitId,
            decimal defaultTaxPercent, decimal defaultDutyPercent, 
            bool isExemptFromPurchaseTaxesAndDuties, bool isExemptFromSalesTaxesAndDuties, 
            decimal? minimumStockLevel, decimal? maximumStockLevel, string description, bool isActive, short? defaultStockId,
            List<(string code, short? unitId)> extraCodes, List<(short unitId, decimal conversionRate)> extraUnits)
        {
            extraCodes.RemoveDuplicatesBy(x => x.code);            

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

            codes.RemoveWhere(c => c.IsPrimary == false && !extraCodes.Any(ec => c.Code == ec.code));

            foreach (var extraCode in extraCodes)
            {
                if (extraCode.code == code)
                    continue;

                var oldCode = codes.FirstOrDefault(x => x.Code == extraCode.code);
                if (oldCode is null)
                    codes.Add(new(Id, extraCode.code, extraCode.unitId, false));
                else
                    oldCode.Update(extraCode.code, extraCode.unitId, false);
            }

            extraUnits.RemoveDuplicatesBy(x => x.unitId);

            if (PrimaryUnitId != primaryUnitId) 
            {
                var oldPrimaryUnit = units.FirstOrDefault(x => x.UnitId == PrimaryUnitId);
                var newPrimaryUnit = units.FirstOrDefault(x => x.UnitId == primaryUnitId);

                if(oldPrimaryUnit is not null)
                    units.Remove(oldPrimaryUnit);

                if (newPrimaryUnit is not null)
                    units.Remove(newPrimaryUnit);

                units.Add(new(Id, primaryUnitId, 1, true));
            }

            units.RemoveWhere(u => u.IsPrimary == false && !extraUnits.Any(eu => eu.unitId == u.UnitId));

            foreach (var extraUnit in extraUnits) 
            {
                if (extraUnit.unitId == primaryUnitId)
                    continue;

                var oldUnit = units.FirstOrDefault(x => x.UnitId == extraUnit.unitId);
                if (oldUnit is null)
                    units.Add(new(Id, extraUnit.unitId, extraUnit.conversionRate, false));
                else
                    oldUnit.Update(extraUnit.unitId, extraUnit.conversionRate, false);
            }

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
            DefaultStockId = Type == ItemType.Service ? null : defaultStockId;

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }
}
