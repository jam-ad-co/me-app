using App.Core.Domain.Entites;
using App.Framework.Domain.Entities;
using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Common.Items
{
    public class Item : AuditableVersionedApplicationAggregateRoot<Item, int>
    {
        private List<ItemCode> codes = [];
        private List<ItemUnit> units = [];


        public string Code { get; private set; }
        public string Title { get; private set; }
        public ItemType Type { get; private set; }
        public short? GroupId { get; private set; }
        public short PrimaryUnitId { get; private set; }
        public short DefaultStockId { get; private set; }
        public decimal DefaultTaxPercent { get; private set; }
        public decimal DefaultDutyPercent { get; private set; }
        public decimal? MinimumStockLevel { get; private set; }
        public decimal? MaximumStockLevel { get; private set; }
        public string Description { get; private set; }
        public bool IsActive { get; private set; }

        public IReadOnlyList<ItemCode> Codes => codes;
        public IReadOnlyList<ItemUnit> Units => units;
    }

    public class ItemCode : Entity<int> 
    {
        public int ItemId { get; private set; }
        public string Code { get; private set; }
        public short? UnitId { get; private set; }
        public bool IsPrimary { get; private set; }
    }

    public class ItemUnit : Entity<int> 
    {
        public int ItemId { get; private set; }
        public short UnitId { get; private set; }
        public decimal ConversionRate { get; private set; }
        public bool IsPrimary { get; private set; }
    }

    public enum ItemType 
    {
        [Title("کالا")]
        Good = 1,

        [Title("خدمت")]
        Service = 2
    }
}
