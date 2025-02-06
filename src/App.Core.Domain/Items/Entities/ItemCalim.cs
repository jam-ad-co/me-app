using App.Framework.Domain.Entities;

namespace App.Core.Domain.Items.Entities
{
    public class ItemCalim : Entity<long> 
    {
        public long ItemId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
