using App.Framework.Domain.Entities;

namespace App.Core.Domain.Sales.SalesInvoices
{
    public class SalesInvoiceCliam : Entity<long> 
    {
        public const int KeyMaxLength = 64;
        public const int ValueMaxLenght = 4000;

        private SalesInvoiceCliam()
        {
        }

        public SalesInvoiceCliam(long salesInvoiceId, string key, string value)
        {
            SalesInvoiceId = salesInvoiceId;
            Key = key;
            Value = value;
        }

        public long SalesInvoiceId { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }

        public void Update(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
