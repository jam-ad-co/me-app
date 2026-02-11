using App.Framework.Domain.Entities;

namespace App.Core.Domain.Inventory.WarehouseIssues
{
    public class WarehouseIssueClaim : Entity<long> 
    {
        public const int KeyMaxLength = 64;
        public const int ValueMaxLenght = 4000;

        private WarehouseIssueClaim()
        {
        }

        public WarehouseIssueClaim(long warehouseIssueId, string key, string value)
        {
            WarehouseIssueId = warehouseIssueId;
            Key = key;
            Value = value;
        }

        public long WarehouseIssueId { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }

        public void Update(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
