using App.Framework.Domain.Entities;

namespace App.Core.Domain.Trade.PurchaseReturnInvoices
{
    public class PurchaseReturnInvoiceCliam : Entity<long>
    {
        public const int KeyMaxLength = 64;
        public const int ValueMaxLenght = 4000;

        private PurchaseReturnInvoiceCliam()
        {
        }

        public PurchaseReturnInvoiceCliam(long purchaseReturnInvoiceId, string key, string value)
        {
            PurchaseReturnInvoiceId = purchaseReturnInvoiceId;
            Key = key;
            Value = value;
        }

        public long PurchaseReturnInvoiceId { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }

        public void Update(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
