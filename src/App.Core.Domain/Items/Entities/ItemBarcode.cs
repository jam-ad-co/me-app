using App.Framework.Domain.Entities;

namespace App.Core.Domain.Items.Entities
{
    public class ItemBarcode : Entity<long> 
    {
        public long ItemId { get; set; }
        public string Barcode { get; set; }
        public bool IsDefault { get; set; }
    }
}
