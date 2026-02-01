using App.Framework.Domain.Entities;

namespace App.Core.Domain.Trade.PurchaseInvoices
{
    public class PurchaseInvoiceCliam : Entity<long>
    {
        public const int KeyMaxLength = 64;
        public const int ValueMaxLenght = 4000;

        private PurchaseInvoiceCliam()
        {
        }

        public PurchaseInvoiceCliam(long purchaseInvoiceId, string key, string value)
        {
            PurchaseInvoiceId = purchaseInvoiceId;
            Key = key;
            Value = value;
        }

        public long PurchaseInvoiceId { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }

        public void Update(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
