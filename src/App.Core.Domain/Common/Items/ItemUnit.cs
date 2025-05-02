using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.Items
{
    public class ItemUnit : Entity<int> 
    {
        private ItemUnit() 
        {
        }

        public ItemUnit(int itemId, short unitId, decimal conversionRate, bool isPrimary)
        {
            ItemId = itemId;
            UnitId = unitId;
            ConversionRate = conversionRate;
            IsPrimary = isPrimary;
        }

        public int ItemId { get; private set; }
        public short UnitId { get; private set; }
        public decimal ConversionRate { get; private set; }
        public bool IsPrimary { get; private set; }

        public void Update(short unitId, decimal conversionRate, bool isPrimary)
        {
            UnitId = unitId;
            ConversionRate = conversionRate;
            IsPrimary = isPrimary;
        }
    }
}
