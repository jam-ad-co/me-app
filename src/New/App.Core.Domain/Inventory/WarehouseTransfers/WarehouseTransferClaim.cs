using App.Framework.Domain.Entities;

namespace App.Core.Domain.Inventory.WarehouseTransfers
{
    public class WarehouseTransferClaim : Entity<long> 
    {
        public const int KeyMaxLength = 64;
        public const int ValueMaxLenght = 4000;

        private WarehouseTransferClaim()
        {
        }

        public WarehouseTransferClaim(long warehouseTransferId, string key, string value)
        {
            WarehouseTransferId = warehouseTransferId;
            Key = key;
            Value = value;
        }

        public long WarehouseTransferId { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }

        public void Update(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
