using App.Core.Domain.Units.Entities;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Items.Entities
{
    public class ItemUnit : Entity<long> 
    {
        public long ItemId { get; private set; }
        public long UnitId { get; private set; }
        public decimal ConversionRate { get; private set; }
        public bool IsPrimary { get; private set; }

        public Unit Unit { get; private set; }
    }
}
