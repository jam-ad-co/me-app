using App.Framework.Domain.Entities;

namespace App.Core.Domain.Trade.SalesReturnInvoices
{
    public class SalesReturnInvoiceCliam : Entity<long>
    {
        public const int KeyMaxLength = 64;
        public const int ValueMaxLenght = 4000;

        private SalesReturnInvoiceCliam()
        {
        }

        public SalesReturnInvoiceCliam(long salesReturnInvoiceId, string key, string value)
        {
            SalesReturnInvoiceId = salesReturnInvoiceId;
            Key = key;
            Value = value;
        }

        public long SalesReturnInvoiceId { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }

        public void Update(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
