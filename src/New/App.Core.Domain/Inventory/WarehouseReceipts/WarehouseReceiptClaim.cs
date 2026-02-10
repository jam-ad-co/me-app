using App.Framework.Domain.Entities;

namespace App.Core.Domain.Inventory.WarehouseReceipts
{
    public class WarehouseReceiptClaim : Entity<long> 
    {
        public const int KeyMaxLength = 64;
        public const int ValueMaxLenght = 4000;

        private WarehouseReceiptClaim()
        {
        }

        public WarehouseReceiptClaim(long warehouseReceiptId, string key, string value)
        {
            WarehouseReceiptId = warehouseReceiptId;
            Key = key;
            Value = value;
        }

        public long WarehouseReceiptId { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }

        public void Update(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
