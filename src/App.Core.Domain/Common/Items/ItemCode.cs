using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.Items
{
    public class ItemCode : Entity<int>
    {
        private ItemCode() 
        {
        }

        public ItemCode(int itemId, string code, short? unitId, bool isPrimary)
        {
            ItemId = itemId;
            Code = code;
            UnitId = unitId;
            IsPrimary = isPrimary;
        }

        public int ItemId { get; private set; }
        public string Code { get; private set; }
        public short? UnitId { get; private set; }
        public bool IsPrimary { get; private set; }

        public void Update(string code, short? unitId, bool isPrimary)
        {
            Code = code;
            UnitId = unitId;
            IsPrimary = isPrimary;
        }

        public void Update(bool isPrimary) 
        {
            IsPrimary = isPrimary;
        }
    }
}
