using App.Core.Domain.Categories.Entities;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Items.Entities
{
    public class Item : AggregateRoot<long>, IHaveNumberVersion
    {
        private List<ItemBarcode> barcodes = [];
        private List<ItemUnit> units = [];
        private List<ItemCalim> claims = [];
        public ItemType Type { get; private set; }
        public string Code { get; private set; }
        public string Title { get; private set; }
        public long CategoryId { get; private set; }
        public int Version { get; private set; }
        public decimal TaxPercent { get; private set; }
        public decimal DutyPercent { get; private set; }
        public IReadOnlyList<ItemBarcode> Barcodes => barcodes;
        public IReadOnlyList<ItemUnit> Units => units;
        public IReadOnlyList<ItemCalim> Claims => claims;

        public Category Category { get; private set; }
    }
}
